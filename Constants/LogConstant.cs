

using MapleAppInfra.Logging;

namespace MapleBackEnd.Constants;

/// <summary>
/// ログ定数クラス
/// </summary>
internal static class LogConstant
{
    //ID
    /*
    1000～1999	HTTP・Middleware関連
    2000～2999	Controller関連
    3000～3999	Service関連
    4000～4999	Repository・DB関連
    5000～5999	ファイル・動画配信関連
    6000～6999	認証・認可関連
    7000～7999	予備
    8000～8999	予備
    9000～9999	共通例外・システム障害関連
    */

    internal static readonly Dictionary<int, LogDefinition> Definitions = new()
    {
        // HTTP・Middleware
        { 1001, new(LogLevel.Information, "リクエスト開始 Method:{Method} Path:{Path}") },
        { 1002, new(LogLevel.Information, "リクエスト終了 StatusCode:{StatusCode} ElapsedMs:{ElapsedMs}") },
        { 1003, new(LogLevel.Debug, "リクエスト不良 Action:{Action}") },
        { 1004, new(LogLevel.Information, "リクエスト中断 StatusCode:{StatusCode} HasStarted:{HasStarted} ElapsedMs:{ElapsedMs}") },
        { 1005, new(LogLevel.Error, "リクエスト異常終了 StatusCode:{StatusCode} HasStarted:{HasStarted} ElapsedMs:{ElapsedMs}") },
        { 1006, new(LogLevel.Error, "応答生成時にリクエストIDを取得できませんでした。") },

        // Controller
        { 2001, new(LogLevel.Debug, "動画情報取得API Controller-Resolve開始 MovieId:{MovieId}") },
        { 2002, new(LogLevel.Debug, "動画情報取得API Controller-Resolve 動画IDが空") },
        { 2003, new(LogLevel.Debug, "動画情報取得API Controller-Resolve 動画ID検証完了") },
        { 2004, new(LogLevel.Debug, "動画情報取得API Controller-Resolve 動画が存在しない") },
        { 2005, new(LogLevel.Debug, "動画情報取得API Controller-Resolve完了") },
        { 2006, new(LogLevel.Debug, "動画配信API Controller-Foobar開始") },
        { 2007, new(LogLevel.Debug, "動画配信API Controller-Foobar完了") },
        { 2008, new(LogLevel.Debug, "戦闘状態取得API Controller-GetBattleState 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 2009, new(LogLevel.Debug, "戦闘状態取得API Controller-GetBattleState 完了 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 2010, new(LogLevel.Error, "戦闘状態取得API Controller-GetBattleState 戻り値不正 BattleId:{BattleId} ResultKind:{ResultKind} HasResponseData:{HasResponseData}") },
        { 2011, new(LogLevel.Debug, "手番遷移 Controller-TransitStatus 開始 BattleId:{BattleId} GroupId:{GroupId} RequestedRevision:{RequestedRevision}") },
        { 2012, new(LogLevel.Debug, "手番遷移 Controller-TransitStatus 終了 BattleId:{BattleId} GroupId:{GroupId} ResultKind:{ResultKind}") },
        { 2013, new(LogLevel.Error, "手番遷移 Controller-TransitStatus 戻り値不正 BattleId:{BattleId} GroupId:{GroupId} ResultKind:{ResultKind}") },
        { 2014, new(LogLevel.Error, "ラウンド進行 Controller-IncrementRound 戻り値不正 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 2015, new(LogLevel.Debug, "ラウンド進行 Controller-IncrementRound 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 2016, new(LogLevel.Debug, "ラウンド進行 Controller-IncrementRound 終了 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 2017, new(LogLevel.Debug, "効果付与 Controller-AddEffect 開始 BattleId:{BattleId} CasterId:{CasterId} TargetCount:{TargetCount} RequestedRevision:{RequestedRevision}") },
        { 2018, new(LogLevel.Debug, "効果付与 Controller-AddEffect 終了 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 2019, new(LogLevel.Error, "効果付与 Controller-AddEffect 戻り値不正 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 2020, new(LogLevel.Debug, "効果剥奪 Controller-DeleteEffect 開始 BattleId:{BattleId} EffectId:{EffectId} RequestedRevision:{RequestedRevision}") },
        { 2021, new(LogLevel.Debug, "効果剥奪 Controller-DeleteEffect 終了 BattleId:{BattleId} EffectId:{EffectId} ResultKind:{ResultKind}") },
        { 2022, new(LogLevel.Error, "効果剥奪 Controller-DeleteEffect 戻り値不正 BattleId:{BattleId} EffectId:{EffectId} ResultKind:{ResultKind}") },
        { 2023, new(LogLevel.Debug, "フィールド効果付与 Controller-AddFieldEffect 開始 BattleId:{BattleId} CasterId:{CasterId} RequestedRevision:{RequestedRevision}") },
        { 2024, new(LogLevel.Debug, "フィールド効果付与 Controller-AddFieldEffect 終了 BattleId:{BattleId} CasterId:{CasterId} ResultKind:{ResultKind}") },
        { 2025, new(LogLevel.Error, "フィールド効果付与 Controller-AddFieldEffect 戻り値不正 BattleId:{BattleId} CasterId:{CasterId} ResultKind:{ResultKind}") },
        { 2026, new(LogLevel.Debug, "フィールド効果剥奪 Controller-DeleteFieldEffect 開始 BattleId:{BattleId} FieldEffectId:{FieldEffectId} RequestedRevision:{RequestedRevision}") },
        { 2027, new(LogLevel.Debug, "フィールド効果剥奪 Controller-DeleteFieldEffect 終了 BattleId:{BattleId} FieldEffectId:{FieldEffectId} ResultKind:{ResultKind}") },
        { 2028, new(LogLevel.Error, "フィールド効果剥奪 Controller-DeleteFieldEffect 戻り値不正 BattleId:{BattleId} FieldEffectId:{FieldEffectId} ResultKind:{ResultKind}") },
        { 2029, new(LogLevel.Debug, "戦闘状態復元 Controller-{Operation} 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 2030, new(LogLevel.Debug, "戦闘状態復元 Controller-{Operation} 終了 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 2031, new(LogLevel.Error, "戦闘状態復元 Controller-{Operation} 戻り値不正 BattleId:{BattleId} ResultKind:{ResultKind}") },

        // Service
        { 3001, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 開始 Id:{MovieId}") },
        { 3002, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 配信先URL生成開始 Id:{MovieId}") },
        { 3003, new(LogLevel.Error, "動画配信先URL生成失敗 MovieId:{MovieId}") },
        { 3004, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 完了") },
        { 3005, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 動画なし MovieId:{MovieId}") },
        { 3006, new(LogLevel.Debug, "戦闘状態取得 Service-GetBattleData 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 3007, new(LogLevel.Debug, "戦闘状態取得 Service-GetBattleData REVISION確認 BattleId:{BattleId} RequestedRevision:{RequestedRevision} CurrentRevision:{CurrentRevision}") },
        { 3008, new(LogLevel.Debug, "戦闘状態取得 Service-GetBattleData レスポンスデータ変換開始 BattleId:{BattleId}") },
        { 3009, new(LogLevel.Debug, "戦闘状態取得 Service-GetBattleData 終了 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 3010, new(LogLevel.Error, "戦闘状態取得 Service-GetBattleData 失敗 BattleId:{BattleId}") },
        { 3011, new(LogLevel.Debug, "手番遷移 Service-TransitStatus 開始 BattleId:{BattleId} GroupId:{GroupId} RequestedRevision:{RequestedRevision}") },
        { 3012, new(LogLevel.Debug, "手番遷移 Service-TransitStatus 拒否・取消完了 BattleId:{BattleId} GroupId:{GroupId} ResultKind:{ResultKind} Reason:{Reason}") },
        { 3013, new(LogLevel.Debug, "手番遷移 Service-TransitStatus 行動状態更新 BattleId:{BattleId} GroupId:{GroupId} IsTurnStart:{IsTurnStart}") },
        { 3014, new(LogLevel.Debug, "手番遷移 Service-TransitStatus 確定完了 BattleId:{BattleId} GroupId:{GroupId} Revision:{Revision}") },
        { 3015, new(LogLevel.Error, "手番遷移 Service-TransitStatus 失敗 BattleId:{BattleId} GroupId:{GroupId} RequestedRevision:{RequestedRevision}") },
        { 3016, new(LogLevel.Debug, "手番遷移 Service-TransitStatus 更新0件のため取消 BattleId:{BattleId} GroupId:{GroupId}") },
        { 3017, new(LogLevel.Debug, "ラウンド進行 Service-AddRound 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 3018, new(LogLevel.Debug, "ラウンド進行 Service-AddRound 拒否 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 3019, new(LogLevel.Debug, "ラウンド進行 Service-AddRound 完了 BattleId:{BattleId} BeforeRound:{BeforeRound} AfterRound:{AfterRound} Revision:{Revision}") },
        { 3020, new(LogLevel.Error, "ラウンド進行 Service-AddRound 失敗 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 3021, new(LogLevel.Debug, "効果付与 Service-AddEffect 開始 BattleId:{BattleId} CasterId:{CasterId} TargetCount:{TargetCount} RequestedRevision:{RequestedRevision}") },
        { 3022, new(LogLevel.Debug, "効果付与 Service-AddEffect 拒否 BattleId:{BattleId} Reason:{Reason}") },
        { 3023, new(LogLevel.Debug, "効果付与 Service-AddEffect 確定完了 BattleId:{BattleId} Revision:{Revision}") },
        { 3024, new(LogLevel.Error, "効果付与 Service-AddEffect 失敗 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 3025, new(LogLevel.Debug, "効果剥奪 Service-DeleteEffect 開始 BattleId:{BattleId} EffectId:{EffectId} RequestedRevision:{RequestedRevision}") },
        { 3026, new(LogLevel.Debug, "効果剥奪 Service-DeleteEffect 拒否 BattleId:{BattleId} EffectId:{EffectId} Reason:{Reason}") },
        { 3027, new(LogLevel.Debug, "効果剥奪 Service-DeleteEffect 確定完了 BattleId:{BattleId} EffectId:{EffectId} Revision:{Revision}") },
        { 3028, new(LogLevel.Error, "効果剥奪 Service-DeleteEffect 失敗 BattleId:{BattleId} EffectId:{EffectId} RequestedRevision:{RequestedRevision}") },
        { 3029, new(LogLevel.Debug, "フィールド効果付与 Service-AddFieldEffect 開始 BattleId:{BattleId} CasterId:{CasterId} RequestedRevision:{RequestedRevision}") },
        { 3030, new(LogLevel.Debug, "フィールド効果付与 Service-AddFieldEffect 拒否 BattleId:{BattleId} CasterId:{CasterId} Reason:{Reason}") },
        { 3031, new(LogLevel.Debug, "フィールド効果付与 Service-AddFieldEffect 確定完了 BattleId:{BattleId} CasterId:{CasterId} Revision:{Revision}") },
        { 3032, new(LogLevel.Error, "フィールド効果付与 Service-AddFieldEffect 失敗 BattleId:{BattleId} CasterId:{CasterId} RequestedRevision:{RequestedRevision}") },
        { 3033, new(LogLevel.Debug, "フィールド効果剥奪 Service-DeleteFieldEffect 開始 BattleId:{BattleId} FieldEffectId:{FieldEffectId} RequestedRevision:{RequestedRevision}") },
        { 3034, new(LogLevel.Debug, "フィールド効果剥奪 Service-DeleteFieldEffect 拒否 BattleId:{BattleId} FieldEffectId:{FieldEffectId} Reason:{Reason}") },
        { 3035, new(LogLevel.Debug, "フィールド効果剥奪 Service-DeleteFieldEffect 確定完了 BattleId:{BattleId} FieldEffectId:{FieldEffectId} Revision:{Revision}") },
        { 3036, new(LogLevel.Error, "フィールド効果剥奪 Service-DeleteFieldEffect 失敗 BattleId:{BattleId} FieldEffectId:{FieldEffectId} RequestedRevision:{RequestedRevision}") },
        { 3037, new(LogLevel.Debug, "戦闘状態復元 Service-{Operation} 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },
        { 3038, new(LogLevel.Debug, "戦闘状態復元 Service-{Operation} 拒否 BattleId:{BattleId} ResultKind:{ResultKind}") },
        { 3039, new(LogLevel.Debug, "戦闘状態復元 Service-{Operation} 確定完了 BattleId:{BattleId} HistoryId:{HistoryId}") },
        { 3040, new(LogLevel.Error, "戦闘状態復元 Service-{Operation} 失敗 BattleId:{BattleId} RequestedRevision:{RequestedRevision}") },

        // Repository・DB
        { 4001, new(LogLevel.Debug, "動画情報取得API Repository-GetMovieFromId 開始 id:{MovieId}") },
        { 4002, new(LogLevel.Debug, "動画情報取得API Repository-GetMovieFromId 完了 MovieId:{MovieId} Found:{IsFound}") },
        { 4003, new(LogLevel.Error, "DB接続文字列が未設定です。設定名:{ConnectionName}") },
        { 4004, new(LogLevel.Debug, "戦闘情報 Repository-GetFromId 開始 BattleId:{BattleId}") },
        { 4005, new(LogLevel.Debug, "戦闘情報 Repository-GetFromId 完了 BattleId:{BattleId} Found:{IsFound}") },
        { 4006, new(LogLevel.Debug, "戦闘情報 Repository-IncrementRound 開始 BattleId:{BattleId}") },
        { 4007, new(LogLevel.Debug, "戦闘情報 Repository-IncrementRevision 開始 BattleId:{BattleId}") },
        { 4008, new(LogLevel.Debug, "戦闘情報 Repository-SetRound 開始 BattleId:{BattleId} Round:{Round}") },
        { 4009, new(LogLevel.Debug, "戦闘情報 Repository-{Operation} 更新SQL完了 BattleId:{BattleId} AffectedRows:{AffectedRows}") },
        { 4010, new(LogLevel.Error, "戦闘情報 Repository-{Operation} トランザクションなし BattleId:{BattleId}") },
        { 4011, new(LogLevel.Error, "戦闘情報 Repository-{Operation} 更新件数不正 BattleId:{BattleId} AffectedRows:{AffectedRows}") },
        { 4012, new(LogLevel.Debug, "キャラクタ取得開始 CharacterId:{CharacterId}") },
        { 4013, new(LogLevel.Debug, "キャラクタ取得完了 CharacterId:{CharacterId} Found:{Found}") },
        { 4014, new(LogLevel.Debug, "グループ所属キャラクタ一覧取得開始 GroupId:{GroupId}") },
        { 4015, new(LogLevel.Debug, "グループ所属キャラクタ一覧取得完了 GroupId:{GroupId} Count:{Count}") },
        { 4016, new(LogLevel.Debug, "グループ取得開始 GroupId:{GroupId}") },
        { 4017, new(LogLevel.Debug, "グループ取得完了 GroupId:{GroupId} Found:{Found}") },
        { 4018, new(LogLevel.Debug, "戦闘所属グループ一覧取得開始 BattleId:{BattleId}") },
        { 4019, new(LogLevel.Debug, "戦闘所属グループ一覧取得完了 BattleId:{BattleId} Count:{Count}") },
        { 4020, new(LogLevel.Debug, "行動状態遷移開始 GroupId:{GroupId}") },
        { 4021, new(LogLevel.Debug, "行動状態復元開始 BattleId:{BattleId}") },
        { 4022, new(LogLevel.Debug, "行動状態初期化開始 BattleId:{BattleId}") },
        { 4023, new(LogLevel.Debug, "復元対象の検証完了 BattleId:{BattleId} Count:{Count}") },
        { 4024, new(LogLevel.Debug, "行動状態の復元SQL完了 BattleId:{BattleId} Status:{Status} AffectedRows:{AffectedRows}") },
        { 4025, new(LogLevel.Debug, "グループ更新完了 Operation:{Operation} TargetId:{TargetId} AffectedRows:{AffectedRows}") },
        { 4026, new(LogLevel.Error, "グループ更新トランザクションなし Operation:{Operation} TargetId:{TargetId}") },
        { 4027, new(LogLevel.Error, "グループ更新件数不正 Operation:{Operation} TargetId:{TargetId} ExpectedRows:{ExpectedRows} AffectedRows:{AffectedRows}") },
        { 4028, new(LogLevel.Error, "復元対象グループIDの集合が不一致 BattleId:{BattleId} ExpectedCount:{ExpectedCount} SuppliedCount:{SuppliedCount}") },
        { 4029, new(LogLevel.Error, "復元先の状態値が不正または行動中のグループが複数 BattleId:{BattleId}") },

        // DBトランザクション管理
        { 4030, new(LogLevel.Debug, "DBトランザクション操作開始 Operation:{Operation}") },
        { 4031, new(LogLevel.Debug, "DBトランザクション操作対象 Operation:{Operation} TransactionId:{TransactionId}") },
        { 4032, new(LogLevel.Debug, "DBトランザクション操作完了 Operation:{Operation} TransactionId:{TransactionId}") },
        { 4033, new(LogLevel.Debug, "未破棄のDBトランザクションを破棄開始 TransactionId:{TransactionId}") },
        { 4034, new(LogLevel.Error, "DBトランザクションが既に存在します。") },
        { 4035, new(LogLevel.Error, "操作対象のDBトランザクションがありません。 Operation:{Operation}") },
        { 4036, new(LogLevel.Error, "破棄済みのTransactionManagerが呼び出されました。 Operation:{Operation}") },

        // 効果・フィールド効果
        { 4037, new(LogLevel.Debug, "効果付与開始 CasterId:{CasterId} TargetCount:{TargetCount}") },
        { 4038, new(LogLevel.Debug, "効果操作開始 Operation:{Operation} TargetId:{TargetId}") },
        { 4039, new(LogLevel.Debug, "効果更新SQL完了 Operation:{Operation} AffectedRows:{AffectedRows}") },
        { 4040, new(LogLevel.Error, "効果更新トランザクションなし Operation:{Operation}") },
        { 4041, new(LogLevel.Debug, "効果ターン更新SQL完了 GroupId:{GroupId} DeletedRows:{DeletedRows} UpdatedRows:{UpdatedRows}") },
        { 4042, new(LogLevel.Debug, "フィールド効果操作開始 Operation:{Operation} TargetId:{TargetId}") },
        { 4043, new(LogLevel.Debug, "フィールド効果更新SQL完了 Operation:{Operation} AffectedRows:{AffectedRows}") },
        { 4044, new(LogLevel.Error, "フィールド効果更新トランザクションなし Operation:{Operation}") },
        { 4045, new(LogLevel.Debug, "フィールド効果ターン更新SQL完了 GroupId:{GroupId} DeletedRows:{DeletedRows} UpdatedRows:{UpdatedRows}") },
        { 4046, new(LogLevel.Debug, "戦闘情報 Repository-GetRevision 開始 BattleId:{BattleId}") },
        { 4047, new(LogLevel.Debug, "戦闘情報 Repository-GetRevision 完了 BattleId:{BattleId} Revision:{Revision}") },
        { 4048, new(LogLevel.Debug, "戦闘状態取得開始 BattleId:{BattleId}") },
        { 4049, new(LogLevel.Debug, "戦闘状態取得完了 BattleId:{BattleId} Revision:{Revision} GroupCount:{GroupCount} CharacterCount:{CharacterCount} EffectCount:{EffectCount} FieldEffectCount:{FieldEffectCount}") },
        { 4050, new(LogLevel.Error, "存在確認済みの戦闘状態を取得できませんでした。 BattleId:{BattleId}") },
        { 4051, new(LogLevel.Error, "戦闘状態取得トランザクションなし BattleId:{BattleId}") },

        // 操作履歴
        { 4052, new(LogLevel.Debug, "操作履歴処理開始 Operation:{Operation} BattleId:{BattleId}") },
        { 4053, new(LogLevel.Debug, "操作履歴登録完了 BattleId:{BattleId} HistoryId:{HistoryId} DeletedRedoCount:{DeletedRedoCount}") },
        { 4054, new(LogLevel.Debug, "操作履歴一覧取得完了 BattleId:{BattleId} HistoryCount:{HistoryCount}") },
        { 4055, new(LogLevel.Debug, "復元対象取得完了 Operation:{Operation} BattleId:{BattleId} Found:{Found}") },
        { 4056, new(LogLevel.Error, "操作履歴処理トランザクションなし Operation:{Operation} BattleId:{BattleId} HistoryId:{HistoryId}") },
        { 4057, new(LogLevel.Debug, "操作履歴の取り消し状態更新開始 HistoryId:{HistoryId} IsUndone:{IsUndone}") },
        { 4058, new(LogLevel.Debug, "操作履歴の取り消し状態更新完了 HistoryId:{HistoryId} IsUndone:{IsUndone}") },
        { 4059, new(LogLevel.Error, "操作履歴の更新件数が不正です。 HistoryId:{HistoryId} AffectedRows:{AffectedRows}") },

        // 共通例外・システム障害
        { 9001, new(LogLevel.Error, "サーバーエラー") },
    };

}
