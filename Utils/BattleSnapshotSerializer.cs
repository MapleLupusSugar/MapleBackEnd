using System.Text.Json;
using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Utils;

/// <summary>
/// 操作履歴の更新前・更新後に共通する復元用JSONを生成する。
/// </summary>
internal static class BattleSnapshotSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string Serialize(BattleStateDto state)
    {
        // 取得用DTOに項目が増えても履歴形式が変わらないよう、復元対象だけを列挙する。
        var snapshot = new
        {
            state.Round,
            Groups = state.Groups.Select(g => new { g.Id, g.Status }),
            Effects = state.Effects
                .Where(e => e.RemainingTurns is null or > 0)
                .Select(e => new
                {
                    e.Id, e.CasterId, e.TargetId, e.Name, e.RemainingTurns, e.Description
                }),
            FieldEffects = state.FieldEffects
                .Where(e => e.RemainingTurns is null or > 0)
                .Select(e => new
                {
                    e.Id, e.CasterId, e.Name, e.CenterX, e.CenterY, e.Radius,
                    e.RemainingTurns, e.Description
                })
        };

        return JsonSerializer.Serialize(snapshot, Options);
    }
}
