using MapleBackEnd.Constants;
using Microsoft.Extensions.Logging;

namespace MapleBackEnd.Utils;

public static class LoggerExtensions
{
    /// <summary>イベントIDに対応するログを出力する。引数はテンプレートの出現順に渡す。</summary>
    public static void WriteLog(this ILogger logger, int eventId, params object?[] args)
        => logger.WriteLog(null, eventId, args);

    /// <summary>例外をメッセージ引数と分けて記録する。</summary>
    public static void WriteLog(this ILogger logger, Exception? exception, int eventId, params object?[] args)
    {
        var definition = LogConstant.Find(eventId);
        if (definition is null)
        {
            logger.LogWarning(exception, LogConstant.UNDEFINED_EVENT_ID, eventId);
            return;
        }

        if (!logger.IsEnabled(definition.Level))
            return;

        args ??= [null];
        if (args.Length != definition.ArgumentCount)
        {
            logger.LogWarning(exception,
                LogConstant.ARGUMENT_COUNT_MISMATCH,
                eventId, definition.ArgumentCount, args.Length);
            return;
        }

        // イベントIDで辞書を引くため、解析時にはテンプレートが定数と判定されない。
        // LogConstant に定義した固定文のみを使い、外部入力は引数として渡すため、この呼び出しに限り CA2254 を抑制する。
#pragma warning disable CA2254
        logger.Log(definition.Level, new EventId(eventId), exception, definition.Message, args);
#pragma warning restore CA2254
    }
}
