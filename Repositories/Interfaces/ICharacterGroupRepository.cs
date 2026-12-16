using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// キャラクタグループの取得と行動状態の更新を行う。更新には呼び出し元の明示的なDBトランザクションが必要。
    /// </summary>
    public interface ICharacterGroupRepository
    {
        /// <summary>
        /// 指定したキャラクタグループを変更追跡なしで取得する。
        /// </summary>
        /// <param name="id">キャラクタグループID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>該当するキャラクタグループ。存在しない場合はnull。</returns>
        Task<CharacterGroup?> GetFromId(int id, CancellationToken cancelToken);

        /// <summary>
        /// 指定した戦闘に所属する全キャラクタグループを変更追跡なしで取得する。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>ID昇順の一覧。該当するレコードがなければ空のリスト。</returns>
        Task<List<CharacterGroup>> GetFromBattleId(int battleId, CancellationToken cancelToken);

        /// <summary>
        /// 未行動から行動中、または行動中から行動済へ1段階進める。
        /// 他グループの行動状態は呼び出し元で検証する。
        /// </summary>
        /// <param name="groupId">対象グループID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>状態遷移の完了を表すタスク。</returns>
        /// <exception cref="InvalidOperationException">トランザクション未開始、対象なし、行動済などで1件更新できない場合。</exception>
        Task TransitStatus(int groupId, CancellationToken cancelToken);

        /// <summary>
        /// Undo・Redo用に、指定戦闘の全グループの行動状態のみを復元する。
        /// </summary>
        /// <param name="battleId">復元対象の戦闘ID</param>
        /// <param name="statuses">グループIDをキー、復元先の行動状態を値とする全件分の辞書。</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>状態復元の完了を表すタスク。</returns>
        /// <exception cref="InvalidOperationException">トランザクション未開始、ID集合・状態・更新件数が不正な場合。</exception>
        Task SetStatuses(int battleId, Dictionary<int, CharacterGroupStatus> statuses, CancellationToken cancelToken);

        /// <summary>
        /// ラウンド更新・一括初期化時に指定戦闘の全グループを未行動に戻す。
        /// </summary>
        /// <param name="battleId">初期化対象の戦闘ID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>状態初期化の完了を表すタスク。</returns>
        /// <exception cref="InvalidOperationException">トランザクション未開始、または更新件数が対象件数と異なる場合。</exception>
        Task ResetStatuses(int battleId, CancellationToken cancelToken);
    }
}
