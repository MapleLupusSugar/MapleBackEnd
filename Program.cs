using MapleBackEnd.Constants;
using MapleBackEnd.Handlers;
using MapleBackEnd.Middlewares;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Services;
using MapleBackEnd.Transactions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using static MapleBackEnd.Constants.ConstantValues;

// コンテナ構築準備
var builder = WebApplication.CreateBuilder(args);

// サービスクラスのDI登録
builder.Services.AddScoped<IMovieDnsService, MovieDnsService>();

// Repositoryと同じScoped AppDbContextを使って更新範囲を管理する。
builder.Services.AddScoped<ITransactionManager, TransactionManager>();

// リポジトリクラスのDI登録
builder.Services.AddScoped<IMovieInfoRepository, MovieInfoRepository>();
builder.Services.AddScoped<IBattleRepository, BattleRepository>();
builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();
builder.Services.AddScoped<IEffectRepository, EffectRepository>();
builder.Services.AddScoped<IFieldEffectRepository, FieldEffectRepository>();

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
builder.Services.AddDbContext<AppDbContext>((services, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString(CONNECTION_STRING_NAME);
    if (connectionString is null)
    {
        var logger = services.GetRequiredService<ILogger<AppDbContext>>();
        logger.ConnectionStringMissing(CONNECTION_STRING_NAME);
        throw new InvalidOperationException(ExceptionMessage.NO_CONNECTION_STRING);
    }

    options.UseSqlServer(connectionString);
});

//ここでModelStateの検証でリクエスト不正だった場合のレスポンス生成設定
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            //DIコンテナからレスポンスファクトリを取り出す ロガーも
            var factory = context.HttpContext.RequestServices.GetRequiredService<ResponseFactory>();
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(PROGRAM_CS_LOGGER);

            logger.RequestInvalid(context.ActionDescriptor.DisplayName);

            return new BadRequestObjectResult(factory.CreateError(Errors.InvalidRequest));
        };
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 標準ログプロバイダーの解除
builder.Logging.ClearProviders();

// Serilogの登録
builder.Services.AddSerilog((services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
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
