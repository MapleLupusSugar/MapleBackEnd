# MapleBackEnd システム構成

対象は `feature/v1.2.0/movieDNS` の [8b9d259](https://github.com/MapleLupusSugar/MapleBackEnd/tree/8b9d2597f378a2b220160ef7318a39bfb74db958)。2026年12月12日時点のソースコードと設定ファイルに基づく。以下の応答例は説明用。

MapleBackEnd は ASP.NET Core 10 で動作する動画情報 API である。動画 ID を受け取り、SQL Server から動画名と投稿者名を取得し、配信先の相対 URL を生成する。**動画情報の取得まで実装済み。配信先は現在、本文のない HTTP 200 を返す。**

## 1. システム全体図

```mermaid
flowchart TD
    client["クライアント"] --> host["Kestrel"]
    subgraph api["MapleBackEnd / ASP.NET Core"]
        host --> log["RequestLoggingMiddleware"]
        log --> err["例外処理ミドルウェア"]
        err --> mvc["認可・MVC モデルバインド・検証"]
        mvc -->|GET /api/movie-dns| dns["MovieDnsController"]
        mvc -->|GET /api/stream| stream["MovieStreamController"]
        stream --> stub["200 OK・本文なし"]
        dns --> service["MovieDnsService"]
        service --> link["LinkGenerator"]
        service --> repo["MovieInfoRepository"]
        repo --> dbctx["AppDbContext / EF Core"]
        err -.->|未処理例外| handler["GlobalExceptionHandler"]
        handler --> factory["ResponseFactory"]
        mvc -.->|モデル検証失敗| factory
        dns --> factory
    end
    dbctx --> db[("SQL Server / dbo.MOVIE_INFO")]
```

図の矢印は主な呼び出し先を示す。サービスは名前付きルート `GetMovieStream` を使って URL を組み立てる。配信先へのアクセスはクライアントによる別の HTTP リクエストになる。

## 2. API と処理の流れ

| メソッド・パス | ルート名 | 実装と役割 |
|---|---|---|
| `GET /api/movie-dns?id={GUID}` | `GetStreamUrl` | [MovieDnsController.Resolve](Controllers/MovieDnsController.cs) が動画情報を JSON で返す |
| `GET /api/stream?id={GUID}` | `GetMovieStream` | [MovieStreamController.Foobar](Controllers/MovieStreamController.cs) は引数を取らず、常に `Ok()` を返す。ID による検索、ファイル読み出し、Range 配信は未実装 |

### 動画情報を取得する場合

1. MVC がクエリを [MovieDnsRequest](Models/Requests/MovieDnsRequest.cs) にバインドする。GUID への変換エラーなどでモデル検証に失敗すると、[Program.cs](Program.cs) の共通処理が 400 を返す。
2. コントローラは `Guid.Empty` を拒否し、有効な ID とキャンセルトークンをサービスに渡す。
3. [MovieDnsService](Services/MovieDnsService.cs) は [MovieInfoRepository](Repositories/MovieInfoRepository.cs) に検索を依頼する。リポジトリは `AsNoTracking()` と `FirstOrDefaultAsync` で主キーが一致する先頭の1件を取得する。キャンセルトークンは DB 検索まで伝わる。
4. 取得結果が `null` ならサービスも `null` を返し、コントローラが 404 を返す。取得できた場合は `LinkGenerator.GetPathByName` で配信先を生成する。ルートに ID のパス変数がないため、ID はクエリに入る。
5. サービスが動画名・投稿者名・配信先を [MovieDnsResponseData](Models/Responses/ResponseData/MovieDnsResponseData.cs) に詰め、コントローラが [ResponseFactory](Models/Responses/ResponseFactory.cs) で成功応答を作る。

### リクエストと応答の例

```http
GET /api/movie-dns?id=82c1c074-c27a-4385-b239-cf024a05f1ef HTTP/1.1
Host: 127.0.0.1:5100
```

```json
{
  "traceId": "example-request-01",
  "timeStamp": "2026-12-12T00:00:00+00:00",
  "data": {
    "name": "サンプル動画",
    "author": "投稿者名",
    "movieUrl": "/api/stream?id=82c1c074-c27a-4385-b239-cf024a05f1ef"
  }
}
```

`movieUrl` は先頭が `/` のパス。フロントエンドと API のホストやポートが異なる場合は、API の公開先を基準に解決する。動画情報取得の成功は、DB の該当行を取得して URL を生成できたことを示す。ファイルの存在確認は行っていない。

### エラー応答

| HTTP | errorCode | 発生条件 |
|---|---|---|
| 400 | `INVALID_REQUEST` | モデル検証失敗。例として `?id=abc` |
| 400 | `INVALID_MOVIE_ID` | アクションで ID が `Guid.Empty` と判定された |
| 404 | `MOVIE_NOT_FOUND` | 指定 ID に一致する行がない |
| 500 | `SERVER_ERROR` | 配信先 URL の生成失敗や DB 例外などを共通例外ハンドラが処理した |

```json
{
  "traceId": "example-request-02",
  "timeStamp": "2026-12-12T00:01:00+00:00",
  "errorCode": "MOVIE_NOT_FOUND",
  "errorMessage": "動画が見つかりません。"
}
```

[BaseResponse](Models/Responses/BaseResponse.cs) の共通項目は、HTTP リクエストを識別する `traceId` と応答オブジェクト生成時の UTC 日時 `timeStamp`。成功時は `data`、失敗時は `errorCode` と `errorMessage` を加える。

## 3. 依存関係とデータ管理

[Program.cs](Program.cs) が依存関係と HTTP パイプラインを構成する。

| 登録先 | 実装 | 有効期間 |
|---|---|---|
| `IMovieDnsService` | `MovieDnsService` | Scoped（リクエスト単位） |
| `IMovieInfoRepository` | `MovieInfoRepository` | Scoped |
| `AppDbContext` | EF Core 10 SQL Server プロバイダー | Scoped |
| `ResponseFactory` | `IHttpContextAccessor` から現在の TraceIdentifier を取得 | Singleton（アプリ全体で共有） |
| `IExceptionHandler` | [GlobalExceptionHandler](Middlewares/GlobalExceptionHandler.cs) | Singleton |

[AppDbContext.MovieInfos](Models/AppDbContext.cs) は [MovieInfo](Models/Entities/MovieInfo.cs) を通して `dbo.MOVIE_INFO` に対応する。1行で動画1件を管理する。

| 列 | 用途 |
|---|---|
| `ID` | GUID 主キー。検索と配信先 URL 生成に使用 |
| `NAME` / `AUTHOR` | 動画名と投稿者名。各255文字まで |
| `PATH` | サーバー内の動画ファイルの物理パス。最大2048文字。API 応答から除外 |
| `CREATE_DATETIME` / `UPDATE_DATETIME` | 登録・更新日時。テーブル仕様では UTC 管理 |

現在の検索はエンティティ全体を取得する。列型、制約、更新方針は [TABLES.md](TABLES.md) を参照。現行リポジトリが提供する操作は ID 検索のみ。

## 4. 実行環境と設定

| 設定 | 内容 |
|---|---|
| 実行基盤 | [.NET 10 / ASP.NET Core Web SDK](MapleBackEnd.csproj) |
| Kestrel の既定値 | [appsettings.json](appsettings.json) の `http://127.0.0.1:5000` |
| Development | [appsettings.Development.json](appsettings.Development.json) の `http://127.0.0.1:5100`。[http プロファイル](Properties/launchSettings.json) が Development を指定 |
| DB 接続 | `ConnectionStrings:MapleBackEndConnection`。環境変数名は `ConnectionStrings__MapleBackEndConnection`。設定が欠けると DbContext の構成時に例外が発生する |
| OpenAPI | Development のみ `/openapi/v1.json` で定義を公開 |
| 認可 | `UseAuthorization()` を呼び出す。現行の両コントローラには個別の閲覧権限チェックがない |

両設定とも待ち受け先はループバック。外部公開経路や本番 DB の配置はリポジトリの設定からは確定できない。

## 5. ログと障害調査

[RequestLoggingMiddleware](Middlewares/RequestLoggingMiddleware.cs) はリクエストごとに `TraceId` をログスコープに設定する。例外処理ミドルウェアの外側で計測するため、共通ハンドラが 500 を返した場合も終了時に HTTP ステータスと経過時間を記録できる。

| レベル | 記録内容 |
|---|---|
| Information | HTTP メソッド・パス、終了時の StatusCode・ElapsedMs、リクエスト中断、コントローラとサービスの開始・終了 |
| Warning | モデル検証失敗、空の動画 ID、動画情報なし |
| Error | 配信先 URL の生成失敗、共通ハンドラが受け取った例外 |
| Debug | リポジトリの検索開始、検索完了時の MovieId と Found |

調査時は応答の `traceId` から対象リクエストを特定し、終了ログの `StatusCode` と `ElapsedMs`、各層の `MovieId` を照合する。クライアント切断に伴うキャンセルをミドルウェアが捕捉した場合は中断を記録して再送出する。

既定のログレベルは両環境とも Information、`Microsoft.AspNetCore` は Warning。リポジトリの検索ログを確認する場合は `Logging:LogLevel:MapleBackEnd.Repositories` に `Debug` を指定する。
