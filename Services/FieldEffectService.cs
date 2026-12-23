using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

/// <summary>フィールド効果の付与・剥奪を担当する。</summary>
public sealed class FieldEffectService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    IFieldEffectRepository fieldEffectRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    ILogger<FieldEffectService> logger) : IFieldEffectService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly IFieldEffectRepository _fieldEffectRepository = fieldEffectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly ILogger<FieldEffectService> _logger = logger;

    /// <inheritdoc />
    public Task<FieldEffectResultKind> AddFieldEffect(int battleId, AddFieldEffectRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public Task<FieldEffectResultKind> DeleteFieldEffect(int battleId, int fieldEffectId, DeleteFieldEffectRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
