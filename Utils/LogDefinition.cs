using Microsoft.Extensions.Logging;

namespace MapleBackEnd.Utils;

/// <summary>ログのレベルと構造化メッセージのテンプレート。</summary>
internal sealed record LogDefinition(LogLevel Level, string Message)
{
    // 本プロジェクトのテンプレートでは {名前} を引数の位置に使用する。
    public int ArgumentCount { get; } = Message.Count(c => c == '{');
}
