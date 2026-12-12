namespace MapleBackEnd.Constants;

/// <summary>
/// エラーレスポンスに含めるもの定義
/// </summary>
/// <param name="Code">エラーコード</param>
/// <param name="Message">エラーメッセージ</param>
public sealed record ErrorDefinition(
    string Code,
    string Message
);
