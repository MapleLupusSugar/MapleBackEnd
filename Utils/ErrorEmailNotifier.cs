using System.Net;
using System.Net.Mail;
using System.Threading.Channels;
using Serilog.Core;
using Serilog.Events;
using Serilog.Debugging;

namespace MapleBackEnd.Utils;

/// <summary>リクエスト単位のエラー集約と非同期メール通知。</summary>
public sealed class ErrorEmailNotifier(IConfiguration configuration) : BackgroundService, ILogEventSink
{
    private readonly AsyncLocal<Batch?> current = new();
    private readonly Channel<string> queue = Channel.CreateBounded<string>(
        new BoundedChannelOptions(256) { FullMode = BoundedChannelFullMode.Wait });
    private bool Enabled => configuration.GetValue<bool>("ErrorEmail:Enabled");

    private sealed class Batch(string requestId)
    {
        public readonly string RequestId = requestId;
        public readonly List<string> Lines = [];
        public bool Closed;
        public int Omitted;
    }

    public IDisposable Begin(string requestId)
    {
        if (!Enabled) return new Scope(() => { });
        var previous = current.Value;
        var batch = new Batch(requestId);
        current.Value = batch;
        return new Scope(() =>
        {
            current.Value = previous;
            lock (batch)
            {
                batch.Closed = true;
                if (batch.Lines.Count > 0)
                    Enqueue($"RequestId: {batch.RequestId}\n" +
                        string.Join("\n\n", batch.Lines) +
                        (batch.Omitted > 0 ? $"\n省略: {batch.Omitted} 件" : ""));
            }
        });
    }

    private sealed class Scope(Action close) : IDisposable
    {
        private Action? action = close;
        public void Dispose() => Interlocked.Exchange(ref action, null)?.Invoke();
    }

    public void Emit(LogEvent logEvent)
    {
        if (logEvent.Level < LogEventLevel.Error || !Enabled) return;
        var ids = string.Join(" ", new[] { "ApiId", "RequestId", "EventId", "SourceContext" }
            .Where(logEvent.Properties.ContainsKey)
            .Select(key => $"{key}={logEvent.Properties[key]}"));
        var line = $"{logEvent.Timestamp:O} [{logEvent.Level}] {ids}\n{logEvent.RenderMessage()}\n{logEvent.Exception}";
        if (line.Length > 16000) line = line[..16000] + "\n[truncated]";
        var batch = current.Value;
        if (batch is not null)
        {
            lock (batch)
            {
                if (!batch.Closed)
                {
                    if (batch.Lines.Count < 50) batch.Lines.Add(line);
                    else batch.Omitted++;
                    return;
                }
            }
        }
        Enqueue(line);
    }

    private void Enqueue(string body)
    {
        if (!queue.Writer.TryWrite(body))
            SelfLog.WriteLine("Error email queue full; notification dropped.");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var body in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                var settings = configuration.GetSection("ErrorEmail");
                using var message = new MailMessage(settings["From"]!, settings["To"]!,
                    "[MapleBackEnd] Error notification", body);
                using var client = new SmtpClient(settings["Host"]!, settings.GetValue("Port", 587))
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false
                };
                if (!string.IsNullOrWhiteSpace(settings["Username"]))
                    client.Credentials = new NetworkCredential(settings["Username"], settings["Password"]);
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(30));
                await client.SendMailAsync(message, timeout.Token);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception)
            {
                // Serilogを経由せず、通知失敗による再帰を防止する。
                Console.Error.WriteLine("MapleBackEnd: error email delivery failed.");
            }
        }
    }
}
