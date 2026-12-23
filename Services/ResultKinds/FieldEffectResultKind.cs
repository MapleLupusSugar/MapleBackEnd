namespace MapleBackEnd.Services;

/// <summary>
/// フィールド効果の付与・剥奪に共通する処理結果種別。
/// </summary>
public enum FieldEffectResultKind
{
    /// <summary>フィールド効果の付与または剥奪に成功した。</summary>
    Success,

    /// <summary>
    /// 戦闘が存在しない、REVISIONが一致しない、または指定した戦闘に術者や剥奪対象の効果が存在しない。
    /// </summary>
    StateConflict
}
