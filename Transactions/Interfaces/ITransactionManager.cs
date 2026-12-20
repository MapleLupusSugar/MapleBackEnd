using System.Data;

namespace MapleBackEnd.Transactions;

/// <summary>
/// 同じDIスコープ内の複数のRepositoryにまたがるトランザクションを管理する。
/// Serviceは各操作を順番にawaitし、更新範囲を決定する。
/// </summary>
public interface ITransactionManager
{
    /// <summary>
    /// トランザクションを開始する。入れ子の開始は許可しない。
    /// </summary>
    /// <param name="isolationLevel">分離レベル。取得はsnapshot, 更新はreadcomittedに指定する。</param>
    /// <param name="cancelToken">開始処理のキャンセルトークン。</param>
    /// <returns>開始の完了を表すタスク。</returns>
    /// <exception cref="InvalidOperationException">既にトランザクションが存在する場合。</exception>
    Task Begin(IsolationLevel isolationLevel, CancellationToken cancelToken);

    /// <summary>
    /// 開始したトランザクションを確定する。DBの確定処理に失敗した場合はRollbackを試行できる。
    /// </summary>
    /// <param name="cancelToken">確定処理のキャンセルトークン。</param>
    /// <returns>確定と後処理の完了を表すタスク。</returns>
    /// <exception cref="InvalidOperationException">この管理クラスが開始したトランザクションがない場合。</exception>
    Task Commit(CancellationToken cancelToken);

    /// <summary>
    /// 開始したトランザクションを取り消す。
    /// </summary>
    /// <param name="cancelToken">取消処理のキャンセルトークン。要求の中断後も有効なものを指定する。</param>
    /// <returns>取消と後処理の完了を表すタスク。</returns>
    /// <exception cref="InvalidOperationException">この管理クラスが開始したトランザクションがない場合。</exception>
    Task Rollback(CancellationToken cancelToken);
}
