using MapleBackEnd.Handlers;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// サービスクラスのDI登録
builder.Services.AddScoped<IMovieDnsService, MovieDnsService>();

// リポジトリクラスのDI登録
builder.Services.AddScoped<IMovieInfoRepository, MovieInfoRepository>();

// 例外ハンドラクラスのDI登録
// こいつらはシングルトンとして登録される
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 標準のエラー処理基盤の登録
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
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogWarning("モデル検証失敗。400 INVALID_REQUEST Action:{Action} TraceId:{TraceId}",
                context.ActionDescriptor.DisplayName, context.HttpContext.TraceIdentifier);

            return new BadRequestObjectResult(new ErrorResponse()
            {
                TraceId = context.HttpContext.TraceIdentifier,
                ErrorCode = "INVALID_REQUEST",
                ErrorMessage = "リクエストパラメータが不正です。"
            });
        };
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// アプリをビルド
var app = builder.Build();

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
