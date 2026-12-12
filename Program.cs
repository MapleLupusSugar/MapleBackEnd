using MapleBackEnd.Handlers;
using MapleBackEnd.Middlewares;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// コンテナ構築準備
var builder = WebApplication.CreateBuilder(args);

// サービスクラスのDI登録
builder.Services.AddScoped<IMovieDnsService, MovieDnsService>();

// リポジトリクラスのDI登録
builder.Services.AddScoped<IMovieInfoRepository, MovieInfoRepository>();

//HTTPコンテキストアクセサ登録
builder.Services.AddHttpContextAccessor();
// レスポンスファクトリクラスのシングルトン登録
builder.Services.AddSingleton<ResponseFactory>();

// 例外ハンドラクラスのDI登録
// こいつらはシングルトンとして登録される
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 標準のエラー処理基盤のDI登録
builder.Services.AddProblemDetails();

// DBコンテキストのDI登録
builder.Services.AddDbContext<AppDbContext>(options =>
{
   options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "MapleBackEndConnection")
        ?? throw new InvalidOperationException("DB接続文字列が設定されていません。")
   );
});

//ここでModelStateの検証でリクエスト不正だった場合のレスポンス生成設定
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            //DIコンテナからレスポンスファクトリを取り出す ロガーも
            var factory = context.HttpContext.RequestServices.GetRequiredService<ResponseFactory>();
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();

            logger.LogWarning("モデル検証失敗。400 INVALID_REQUEST Action:{Action}",
                context.ActionDescriptor.DisplayName);

            return new BadRequestObjectResult(factory.CreateError("INVALID_REQUEST", "リクエストパラメータが不正です。"));
        };
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ログの形式を整える
builder.Logging.AddSimpleConsole(options =>
{
    options.IncludeScopes = true; //TraceId表示
    options.SingleLine = true; //一行表示
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff"; //タイムスタンプのフォーマット
    options.UseUtcTimestamp = false; //サーバのローカル時刻を使う
    options.ColorBehavior = Microsoft.Extensions.Logging.Console.LoggerColorBehavior.Enabled;
});

// アプリをビルド
var app = builder.Build();

// ミドルウェア使用
app.UseMiddleware<RequestLoggingMiddleware>();

// 例外ハンドラ有効化
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
