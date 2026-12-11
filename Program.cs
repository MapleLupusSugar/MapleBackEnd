using MapleBackEnd.Models;
using MapleBackEnd.Repositories;
using MapleBackEnd.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// サービスクラスのDI登録
builder.Services.AddScoped<IMovieDnsService, MovieDnsService>();

// リポジトリクラスのDI登録
builder.Services.AddScoped<IMovieInfoRepository, MovieInfoRepository>();

// DBコンテキストのDI登録
builder.Services.AddDbContext<AppDbContext>(options =>
{
   options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "MapleBackEndConnection")
        ?? throw new InvalidOperationException("DB接続文字列が設定されていません。")
   );
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
