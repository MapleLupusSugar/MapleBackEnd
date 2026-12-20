using System.Data;
using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Transactions;

/// <summary>
/// Repositoryと共有するDBコンテキスト上で、自身が開始したトランザクションを管理する。
/// DBコンテキストの破棄はDIコンテナに委ねる。
/// </summary>
public sealed class TransactionManager(
    AppDbContext dbContext,
    ILogger<TransactionManager> logger
) : ITransactionManager, IDisposable, IAsyncDisposable
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<TransactionManager> _logger = logger;

    // 開始待ちの間に別の操作が状態チェックをすり抜けることを防ぐ。
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    /// <inheritdoc />
    public async Task Begin(IsolationLevel isolationLevel, CancellationToken cancelToken)
    {
        _logger.TransactionOperationStarted(nameof(Begin));
        await _gate.WaitAsync(cancelToken).ConfigureAwait(false);
        try
        {
            EnsureNotDisposed(nameof(Begin));

            // 他の呼び出し元が開始したトランザクションも引き継がない。
            if (_transaction is not null || _dbContext.Database.CurrentTransaction is not null)
            {
                _logger.TransactionAlreadyActive();
                throw new InvalidOperationException(ExceptionMessage.TRANSACTION_ALREADY_ACTIVE);
            }

            //分離レベルはここで指定している。
            _transaction = await _dbContext.Database.BeginTransactionAsync(isolationLevel, cancelToken).ConfigureAwait(false);
            _logger.TransactionOperationFinished(nameof(Begin), _transaction.TransactionId);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public Task Commit(CancellationToken cancelToken) => CompleteAsync(commit: true, cancelToken);

    /// <inheritdoc />
    public Task Rollback(CancellationToken cancelToken) => CompleteAsync(commit: false, cancelToken);

    /// <summary>
    /// DB操作の成功後に限り保持を解除する。確定失敗時は呼び出し元からの取消に備える。
    /// </summary>
    private async Task CompleteAsync(bool commit, CancellationToken cancelToken)
    {
        var operation = commit ? nameof(Commit) : nameof(Rollback);
        _logger.TransactionOperationStarted(operation);
        await _gate.WaitAsync(cancelToken).ConfigureAwait(false);
        try
        {
            EnsureNotDisposed(operation);
            var transaction = _transaction;
            if (transaction is null)
            {
                _logger.TransactionNotActive(operation);
                throw new InvalidOperationException(ExceptionMessage.TRANSACTION_NOT_ACTIVE);
            }

            var transactionId = transaction.TransactionId;
            _logger.TransactionCompleting(operation, transactionId);
            if (commit)
            {
                await transaction.CommitAsync(cancelToken).ConfigureAwait(false);
            }
            else
            {
                await transaction.RollbackAsync(cancelToken).ConfigureAwait(false);
            }

            // DB操作は完了済み。破棄時に例外が起きても再確定・再取消の対象にしない。
            _transaction = null;
            await transaction.DisposeAsync().ConfigureAwait(false);
            _logger.TransactionOperationFinished(operation, transactionId);
        }
        finally
        {
            _gate.Release();
        }
    }

    private void EnsureNotDisposed(string operation)
    {
        if (_disposed)
        {
            _logger.TransactionManagerDisposed(operation);
            throw new ObjectDisposedException(nameof(TransactionManager), ExceptionMessage.TRANSACTION_MANAGER_DISPOSED);
        }
    }

    /// <summary>
    /// 同期スコープ終了時に未完了のトランザクションを破棄する。
    /// </summary>
    public void Dispose()
    {
        _gate.Wait();
        try
        {
            var transaction = TakeForDisposal();
            if (transaction is not null)
            {
                var transactionId = transaction.TransactionId;
                transaction.Dispose();
                _logger.TransactionOperationFinished(nameof(Dispose), transactionId);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// 非同期スコープ終了時に未完了のトランザクションを破棄する。
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            var transaction = TakeForDisposal();
            if (transaction is not null)
            {
                var transactionId = transaction.TransactionId;
                await transaction.DisposeAsync().ConfigureAwait(false);
                _logger.TransactionOperationFinished(nameof(DisposeAsync), transactionId);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    // 同期・非同期のどちらから破棄されても、同じトランザクションを二度渡さない。
    private IDbContextTransaction? TakeForDisposal()
    {
        _disposed = true;
        var transaction = _transaction;
        _transaction = null;
        if (transaction is not null)
        {
            _logger.TransactionScopeCleanup(transaction.TransactionId);
        }
        return transaction;
    }
}
