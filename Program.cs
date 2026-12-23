using MapleBackEnd.Constants;
using MapleBackEnd.Handlers;
using MapleBackEnd.Middlewares;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Services;
using MapleBackEnd.Transactions;
using Microsoft.EntityFrameworkCore;
using Serilog;
using MapleBackEnd.Utils;
using static MapleBackEnd.Constants.ConstantValues;

// コンテナ構築準備
var builder = WebApplication.CreateBuilder(args);

// サービスクラスのDI登録
builder.Services.AddScoped<IMovieDnsService, MovieDnsService>();
builder.Services.AddScoped<IBattleService, BattleService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IEffectService, EffectService>();
builder.Services.AddScoped<IFieldEffectService, FieldEffectService>();

// Repositoryと同じScoped AppDbContextを使って更新範囲を管理する。
builder.Services.AddScoped<ITransactionManager, TransactionManager>();

// リポジトリクラスのDI登録
builder.Services.AddScoped<IMovieInfoRepository, MovieInfoRepository>();
builder.Services.AddScoped<IBattleRepository, BattleRepository>();
builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();
builder.Services.AddScoped<IEffectRepository, EffectRepository>();
builder.Services.AddScoped<IFieldEffectRepository, FieldEffectRepository>();
builder.Services.AddScoped<IBattleStateRepository, BattleStateRepository>();
builder.Services.AddScoped<IOperationHistoryRepository, OperationHistoryRepository>();

//HTTPコンテキストアクセサ登録
builder.Services.AddHttpContextAccessor();
// レスポンスファクトリクラスのシングルトン登録
builder.Services.AddSingleton<IResponseFactory, ResponseFactory>();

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
        logger.WriteLog(4003, CONNECTION_STRING_NAME);
        throw new InvalidOperationException(ExceptionMessage.NO_CONNECTION_STRING);
    }

    options.UseSqlServer(connectionString);
});

// ModelState不正時の共通ハンドラを設定
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = InvalidModelStateHandler.Handle;
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 標準ログプロバイダーの解除
builder.Logging.ClearProviders();

builder.Services.AddSingleton<ErrorEmailNotifier>();
builder.Services.AddHostedService(services => services.GetRequiredService<ErrorEmailNotifier>());

// Serilogの登録
builder.Services.AddSerilog((services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Sink(services.GetRequiredService<ErrorEmailNotifier>());
});

// アプリをビルド
var app = builder.Build();

// API識別子を取得できるように、リクエストログ処理の前にルーティングを実行する。
app.UseRouting();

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
