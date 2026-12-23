namespace MapleBackEnd.Services;

/// <summary>
/// キャラクタ効果の付与・上書き・剥奪に共通する処理結果種別。
/// </summary>
public enum EffectResultKind
{
    /// <summary>
    /// 効果の付与・上書きまたは剥奪に成功した。
    /// </summary>
    Success,

    /// <summary>
    /// 戦闘が存在しない、REVISIONが一致しない、または指定した戦闘に術者・対象キャラクタ・剥奪対象の効果のいずれかが存在しない。
    /// </summary>
    StateConflict
}
