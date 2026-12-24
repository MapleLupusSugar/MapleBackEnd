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

    /// <summary>
    /// 操作履歴のJSONから、保存対象の戦闘状態を復元する。
    /// </summary>
    public static BattleSnapshot Deserialize(string json)
    {
        var snapshot = JsonSerializer.Deserialize<BattleSnapshot>(json, Options)
            ?? throw new JsonException("戦闘スナップショットがnullです。");

        if (snapshot.Groups.Contains(null) || snapshot.Effects.Contains(null) ||
            snapshot.FieldEffects.Contains(null))
        {
            throw new JsonException("戦闘スナップショットの配列にnullが含まれています。");
        }

        return snapshot;
    }
}

internal sealed record BattleSnapshot(
    int Round,
    GroupSnapshot[] Groups,
    EffectSnapshot[] Effects,
    FieldEffectSnapshot[] FieldEffects);

internal sealed record GroupSnapshot(int Id, byte Status);

internal sealed record EffectSnapshot(
    int Id, int CasterId, int TargetId, string Name, int? RemainingTurns, string? Description);

internal sealed record FieldEffectSnapshot(
    int Id, int CasterId, string Name, int CenterX, int CenterY, int Radius,
    int? RemainingTurns, string? Description);
