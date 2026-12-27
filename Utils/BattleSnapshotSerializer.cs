using System.Text.Json;
using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Utils;

/// <summary>
/// 操作履歴の更新前・更新後に共通する復元用JSONを生成・復元する。
/// </summary>
internal static class BattleSnapshotSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true
    };

    public static string Serialize(BattleStateDto state)
    {
        return JsonSerializer.Serialize(state, Options);
    }

    /// <summary>
    /// 操作履歴から戦闘状態を読み込む。DB復元時は履歴内のIdとRevisionを上書きに使用しない。
    /// </summary>
    public static BattleStateDto Deserialize(string json)
    {
        var state = JsonSerializer.Deserialize<BattleStateDto>(json, Options)
            ?? throw new JsonException("戦闘スナップショットがnullです。");

        if (state.Groups.Contains(null) || state.Characters.Contains(null) ||
            state.Effects.Contains(null) || state.FieldEffects.Contains(null))
        {
            throw new JsonException("戦闘スナップショットの配列にnullが含まれています。");
        }

        return state;
    }
}
