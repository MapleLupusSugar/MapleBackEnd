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
            logger.LogWarning(exception, "未定義のログです。EventId:{RequestedEventId}", eventId);
            return;
        }

        if (!logger.IsEnabled(definition.Level))
            return;

        args ??= [null];
        if (args.Length != definition.ArgumentCount)
        {
            logger.LogWarning(exception,
                "ログの引数の数が一致しません。EventId:{RequestedEventId} Expected:{Expected} Actual:{Actual}",
                eventId, definition.ArgumentCount, args.Length);
            return;
        }

        // テンプレートはイベントID別に LogConstant で一元管理する。
#pragma warning disable CA2254
        logger.Log(definition.Level, new EventId(eventId), exception, definition.Message, args);
#pragma warning restore CA2254
    }
}
