# MapleBackEnd システム構成

対象は `infrastructure/v1.2.0/logging` の [20a7297](https://github.com/MapleLupusSugar/MapleBackEnd/tree/20a7297024f3818871c9482dc2fc11747107d128)。2026年12月12日時点のソースコードと設定ファイルに基づく。以下の応答例は説明用。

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
  "requestId": "example-request-01",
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
  "requestId": "example-request-02",
  "timeStamp": "2026-12-12T00:01:00+00:00",
  "errorCode": "MOVIE_NOT_FOUND",
  "errorMessage": "動画が見つかりません。"
}
```

[BaseResponse](Models/Responses/BaseResponse.cs) の共通項目は、HTTP リクエストを識別する `requestId` と応答オブジェクト生成時の UTC 日時 `timeStamp`。成功時は `data`、失敗時は `errorCode` と `errorMessage` を加える。

## 3. 依存関係とデータ管理

[Program.cs](Program.cs) が依存関係と HTTP パイプラインを構成する。

| 登録先 | 実装 | 有効期間 |
|---|---|---|
| `IMovieDnsService` | `MovieDnsService` | Scoped（リクエスト単位） |
| `IMovieInfoRepository` | `MovieInfoRepository` | Scoped |
| `AppDbContext` | EF Core 10 SQL Server プロバイダー | Scoped |
| `ResponseFactory` | `IHttpContextAccessor` から`HttpContext.TraceIdentifier` を取得し、応答の `RequestId` に設定 | Singleton（アプリ全体で共有） |
| `IExceptionHandler` | [GlobalExceptionHandler](Handlers/GlobalExceptionHandler.cs) | Singleton |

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

### リクエストを追跡する

1. 成功・エラー応答の JSON にある `requestId` の値でログを検索する。[ResponseFactory](Models/Responses/ResponseFactory.cs) は `HttpContext.TraceIdentifier` を応答の `RequestId` に設定する。ログの `RequestId` は ASP.NET Core のリクエストスコープから取り込む。
2. 同じリクエストの開始（1001）で HTTP メソッドとパス、終了（1002）で `StatusCode` と `ElapsedMs` を確認する。[RequestLoggingMiddleware](Middlewares/RequestLoggingMiddleware.cs) が例外処理の外側で計測するため、共通ハンドラが返した 500 も終了ログに含まれる。クライアント切断によるキャンセルを捕捉した場合は 1004 を記録して再送出する。
3. 詳細を調べる場合は、下表の `EventId` で処理箇所を特定する。動画情報の取得と配信先へのアクセスには別々の `RequestId` が付く。

### Serilog の出力設定

[Program.cs](Program.cs) で標準のログプロバイダーをクリアし、Serilog を登録する。各層は `ILogger<T>` に出力し、Serilog が `Enrich.FromLogContext()` でスコープの情報を取り込む。

| 出力先 | 記録項目 |
|---|---|
| コンソール | 日時（ミリ秒まで）、レベル、RequestId、EventId、メッセージ、例外 |
| ファイル | 上記に加えて出力元のカテゴリ（SourceContext） |

ファイルの設定パスは `Logs/MapleBackEnd-.log`。日付ごとに切り替え、同日でも 100 MiB に達すると次のファイルに切り替える。保持上限は **合計30ファイル**。1日に複数ファイルを出力すると、保存期間は30日より短くなる。

| カテゴリ | [基本設定](appsettings.json) | [Development 適用時](appsettings.Development.json) |
|---|---|---|
| 既定 | Warning | Warning |
| `MapleBackEnd` | Information | Debug |
| `Microsoft.Hosting.Lifetime` | Information | Information |

最低レベルは `Serilog:MinimumLevel` で決まる。通常の設定で HTTP の開始・終了を追跡でき、Development では各層の Debug イベントも確認できる。モデル検証失敗の 1003 は `ILogger<Program>` から Information で出力するため、グローバル名前空間の `Program` には既定の Warning が適用され、両環境で出力対象外となる。

### イベント一覧

[LogConstant.cs](Constants/LogConstant.cs) は `LoggerMessage` 属性を使い、イベント番号・レベル・メッセージを定義する。番号は処理の種類を表す。

| EventId | レベル | 記録する処理 |
|---|---|---|
| 1001 / 1002 | Information | HTTP リクエスト開始 / 終了 |
| 1003 / 1004 | Information | モデル検証失敗 / リクエスト中断 |
| 2001 / 2002 / 2003 | Debug | コントローラ開始 / 空の GUID / ID 検証成功 |
| 2004 / 2005 | Debug | 該当動画なし（404） / 成功応答の生成完了 |
| 3001 / 3002 | Debug | サービス開始 / 配信先 URL 生成開始 |
| 3003 | Error | 配信先 URL の生成に失敗し、例外を送出 |
| 3004 | Debug | サービスが成功応答用のデータを生成し、返却する直前 |
| 4001 / 4002 | Debug | DB 検索開始 / 完了。完了時の `Found` で動画の有無を確認 |

**調査時の注意**　現行の 3004 は正常経路で呼ばれるが、メッセージには 3003 と同じ「配信先URL生成失敗」と表示される。URL 生成失敗は 3003（Error）で判別する。たとえば 4002 で `Found` が偽の場合は、2004 を経て 1002 に 404 が記録される。

[GlobalExceptionHandler](Handlers/GlobalExceptionHandler.cs) は例外を Error で記録し、`SERVER_ERROR` を返す。動画配信の仮実装と共通例外ハンドラは直接 `ILogger` を呼び出している。配信の開始・終了メッセージ内にある `TraceId` も、値は同じ `HttpContext.TraceIdentifier` である。
