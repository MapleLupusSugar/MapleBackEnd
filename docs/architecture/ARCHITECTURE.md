# MapleBackEnd システム構成

対象は `infrastructure/v1.2.0/logging`。2026年12月12日時点のソースコードと設定ファイルに基づく。動画APIのURI・入力位置については `feature/v1.2.0/buff_manager_API` の変更を反映した。以下の応答例は説明用。

MapleBackEnd は ASP.NET Core 10 で動作する動画情報 API である。動画 ID を受け取り、SQL Server から動画名と投稿者名を取得し、配信先の相対 URL を生成する。**動画情報の取得まで実装済み。配信先は現在、本文のない HTTP 200 を返す。**

## 1. システム全体図

```mermaid
flowchart TD
    client["クライアント"] --> host["Kestrel"]
    subgraph api["MapleBackEnd / ASP.NET Core"]
        host --> log["RequestLoggingMiddleware"]
        log --> err["例外処理ミドルウェア"]
        err --> mvc["認可・MVC モデルバインド・検証"]
        mvc -->|GET /api/movie-dns/ID| dns["MovieDnsController"]
        mvc -->|GET /api/stream/ID| stream["MovieStreamController"]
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
| `GET /api/movie-dns/{GUID}` | `GetStreamUrl` | [MovieDnsController.Resolve](../../Controllers/MovieDnsController.cs) が動画情報を JSON で返す |
| `GET /api/stream/{GUID}` | `GetMovieStream` | [MovieStreamController.Foobar](../../Controllers/MovieStreamController.cs) はルートからGUIDを受け取り、モデルバインディング成功時は `Ok()` を返す。ID による検索、ファイル読み出し、Range 配信は未実装 |

### 動画情報を取得する場合

1. MVC がルートのIDを [MovieDnsRequest](../../Models/Requests/MovieDnsRequest.cs) にバインドする。GUID への変換エラーなどでモデル検証に失敗すると、[Program.cs](../../Program.cs) の共通処理が 400 を返す。
2. コントローラは `Guid.Empty` を拒否し、有効な ID とキャンセルトークンをサービスに渡す。
3. [MovieDnsService](../../Services/MovieDnsService.cs) は [MovieInfoRepository](../../Repositories/MovieInfoRepository.cs) に検索を依頼する。リポジトリは `AsNoTracking()` と `FirstOrDefaultAsync` で主キーが一致する先頭の1件を取得する。キャンセルトークンは DB 検索まで伝わる。
4. 取得結果が `null` ならサービスも `null` を返し、コントローラが 404 を返す。取得できた場合は `LinkGenerator.GetPathByName` で配信先を生成する。ルートの `{id}` に動画IDを設定する。
5. サービスが動画名・投稿者名・配信先を [MovieDnsResponseData](../../Models/Responses/ResponseData/MovieDnsResponseData.cs) に詰め、コントローラが [ResponseFactory](../../Models/Responses/ResponseFactory.cs) で成功応答を作る。

### リクエストと応答の例

```http
GET /api/movie-dns/82c1c074-c27a-4385-b239-cf024a05f1ef HTTP/1.1
Host: 127.0.0.1:5100
```

```json
{
  "requestId": "example-request-01",
  "timeStamp": "2026-12-12T00:00:00+00:00",
  "data": {
    "name": "サンプル動画",
    "author": "投稿者名",
    "movieUrl": "/api/stream/82c1c074-c27a-4385-b239-cf024a05f1ef"
  }
}
```

`movieUrl` は先頭が `/` のパス。フロントエンドと API のホストやポートが異なる場合は、API の公開先を基準に解決する。動画情報取得の成功は、DB の該当行を取得して URL を生成できたことを示す。ファイルの存在確認は行っていない。

### エラー応答

| HTTP | errorCode | 発生条件 |
|---|---|---|
| 400 | `INVALID_REQUEST` | モデル検証失敗。例として `/api/movie-dns/abc` |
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

[BaseResponse](../../Models/Responses/BaseResponse.cs) の共通項目は、HTTP リクエストを識別する `requestId` と応答オブジェクト生成時の UTC 日時 `timeStamp`。データを持つ成功時は `SuccessResponse<T>` に `data` を加え、共通項目のみの成功時は非ジェネリックな `SuccessResponse` を使用する。`ResponseFactory` の `CreateSuccess<T>(T data)` と `CreateSuccess()` がそれぞれの応答を生成する。失敗時は `errorCode` と `errorMessage` を加える。

## 3. 依存関係とデータ管理

[Program.cs](../../Program.cs) が依存関係と HTTP パイプラインを構成する。

| 登録先 | 実装 | 有効期間 |
|---|---|---|
| `IMovieDnsService` | `MovieDnsService` | Scoped（リクエスト単位） |
| `IMovieInfoRepository` | `MovieInfoRepository` | Scoped |
| `ITransactionManager` | [TransactionManager](../../Transactions/TransactionManager.cs) | Scoped |
| `AppDbContext` | EF Core 10 SQL Server プロバイダー | Scoped |
| `ResponseFactory` | `IHttpContextAccessor` から`HttpContext.TraceIdentifier` を取得し、応答の `RequestId` に設定 | Singleton（アプリ全体で共有） |
| `IExceptionHandler` | [GlobalExceptionHandler](../../Handlers/GlobalExceptionHandler.cs) | Singleton |

[AppDbContext.MovieInfos](../../Models/AppDbContext.cs) は [MovieInfo](../../Models/Entities/MovieInfo.cs) を通して `dbo.MOVIE_INFO` に対応する。1行で動画1件を管理する。

| 列 | 用途 |
|---|---|
| `ID` | GUID 主キー。検索と配信先 URL 生成に使用 |
| `NAME` / `AUTHOR` | 動画名と投稿者名。各255文字まで |
| `PATH` | サーバー内の動画ファイルの物理パス。最大2048文字。API 応答から除外 |
| `CREATE_DATETIME` / `UPDATE_DATETIME` | 登録・更新日時。テーブル仕様では UTC 管理 |

現在の検索はエンティティ全体を取得する。列型、制約、更新方針は [TABLES.md](../database/TABLES.md) を参照。現行リポジトリが提供する操作は ID 検索のみ。

### 複数のRepositoryにまたがるトランザクション

Service は [ITransactionManager](../../Transactions/Interfaces/ITransactionManager.cs) を通して一連の更新の開始・確定・取消を指示する。公開する型は `Task` と `CancellationToken` のみ。リソース単位の Repository から独立した `MapleBackEnd.Transactions` に DB 操作を集約する。

| メソッド | 実行内容と状態 |
|---|---|
| `Task Begin(CancellationToken cancelToken)` | 開始に成功したトランザクションを保持する。既に管理中、または同じコンテキストにトランザクションが存在する場合は二重開始を拒否する。 |
| `Task Commit(CancellationToken cancelToken)` | 確定に成功したら保持を解除して破棄する。確定処理の失敗・キャンセル時は取消を試行できるよう保持する。 |
| `Task Rollback(CancellationToken cancelToken)` | 取消に成功したら保持を解除して破棄する。取消失敗時もスコープ終了時の破棄対象に残す。 |

- 同一 DI スコープで解決した管理クラスと Repository は同じ `AppDbContext` を使う。開始以降の更新 SQL はこのトランザクションに参加する。Service は各呼び出しを順番に await する。
- 二重開始、未開始・完了後の確定や取消は `InvalidOperationException`。完了後は同じ管理クラスで次のトランザクションを開始できる。
- DI スコープ終了時は同期・非同期いずれでも残ったトランザクションを破棄する。コンテキストは DI コンテナが破棄する。管理クラスの破棄後に操作すると `ObjectDisposedException` になる。
- 管理クラス内部の操作は直列に実行する。戦闘単位の排他制御と分離レベルの選定は未確定。業務条件・REVISION・更新件数の検証は各処理の担当層で行う。

## 4. 実行環境と設定

| 設定 | 内容 |
|---|---|
| 実行基盤 | [.NET 10 / ASP.NET Core Web SDK](../../MapleBackEnd.csproj) |
| Kestrel の既定値 | [appsettings.json](../../appsettings.json) の `http://127.0.0.1:5000` |
| Development | [appsettings.Development.json](../../appsettings.Development.json) の `http://127.0.0.1:5100`。[http プロファイル](../../Properties/launchSettings.json) が Development を指定 |
| DB 接続 | `ConnectionStrings:MapleBackEndConnection`。環境変数名は `ConnectionStrings__MapleBackEndConnection`。設定が欠けると DbContext の構成時に例外が発生する |
| OpenAPI | Development のみ `/openapi/v1.json` で定義を公開 |
| 認可 | `UseAuthorization()` を呼び出す。現行の両コントローラには個別の閲覧権限チェックがない |

両設定とも待ち受け先はループバック。外部公開経路や本番 DB の配置はリポジトリの設定からは確定できない。

### 定数とエラー応答の管理

- [ConstantValues.cs](../../Constants/ConstantValues.cs) に API のパス、ルート名、接続文字列のキー、検証ログのカテゴリ、内部例外のメッセージを集約する。配信先の生成と配信アクションは同じ `RouteName.GET_MOVIE_STREAM` を参照する。
- [Errors.cs](../../Constants/Errors.cs) は公開用のコードと文言を [ErrorDefinition](../../Constants/ErrorDefinition.cs) の組で定義する。呼び出し側が HTTP ステータスを決め、`ResponseFactory.CreateError` が定義とリクエスト情報から本文を作る。

## 5. ログと障害調査

### リクエストを追跡する

1. 成功・エラー応答の JSON にある `requestId` の値でログを検索する。[ResponseFactory](../../Models/Responses/ResponseFactory.cs) は `HttpContext.TraceIdentifier` を応答の `RequestId` に設定する。ログの `RequestId` は ASP.NET Core のリクエストスコープから取り込む。
2. 同じリクエストの開始（1001）で HTTP メソッドとパス、終了（1002）で `StatusCode` と `ElapsedMs` を確認する。[RequestLoggingMiddleware](../../Middlewares/RequestLoggingMiddleware.cs) が例外処理の外側で計測するため、共通ハンドラが返した 500 も終了ログに含まれる。クライアント切断によるキャンセルを捕捉した場合は 1004 に中断時の状態を記録する。
3. APIの種類で絞り込む場合は `ApiId` を使用する。詳細を調べる場合は、下表の `EventId` で処理箇所を特定する。動画情報の取得と配信先へのアクセスには別々の `RequestId` が付く。

### API識別子（ApiId）

APIごとに固定の数値を [ConstantValues.cs](../../Constants/ConstantValues.cs) の `ApiId` に定義し、ルート名と対応付ける。ルーティング後の RequestLoggingMiddleware が Serilog の LogContext に設定するため、Controller・Service・Repository・共通例外ハンドラ・開始終了ログに同じ値が付与される。

| ApiId | API |
|---|---|
| 101 | 戦闘情報取得 |
| 102 | ラウンド進行 |
| 103 | Undo |
| 104 | Redo |
| 105 | グループ行動状態遷移 |
| 106 | 効果付与 |
| 107 | 効果剥奪 |
| 108 | フィールド効果付与 |
| 109 | フィールド効果剥奪 |
| 201 | 動画情報取得 |
| 202 | 動画配信 |
| 0 | ルート未選択・未登録 |

新規APIの追加時は固有のルート名と未使用の ApiId を登録し、割り当て済みIDは変更・再利用しない。EventId はログの種類、RequestId は個々のリクエストの識別に引き続き使用する。HTTPリクエストのスコープ外のログでは ApiId は付与されない。無効化中のAPIは有効化されるまで実際のリクエストには対応しない。

### Serilog の出力設定

[Program.cs](../../Program.cs) で標準のログプロバイダーをクリアし、Serilog を登録する。各層は `ILogger<T>` に出力し、Serilog が `Enrich.FromLogContext()` でスコープの情報を取り込む。

| 出力先 | 記録項目 |
|---|---|
| コンソール | 日時（ミリ秒まで）、レベル、RequestId、ApiId、EventId、メッセージ、例外 |
| ファイル | 上記に加えて出力元のカテゴリ（SourceContext） |

ファイルの設定パスは `Logs/MapleBackEnd-.log`。日付ごとに切り替え、同日でも 100 MiB に達すると次のファイルに切り替える。保持上限は **合計30ファイル**。1日に複数ファイルを出力すると、保存期間は30日より短くなる。

| カテゴリ | [基本設定](../../appsettings.json) | [Development 適用時](../../appsettings.Development.json) |
|---|---|---|
| 既定 | Warning | Warning |
| `MapleBackEnd` | Information | Debug |
| `Microsoft.Hosting.Lifetime` | Information | Information |

最低レベルは `Serilog:MinimumLevel` で決まる。モデル検証には `MapleBackEnd.Validation` カテゴリを使うため、1003 は Development の Debug 設定で確認できる。

### ログを追加するときのルール

[LogConstant.cs](../../Constants/LogConstant.cs) のイベント定義辞書に、EventId・ログレベル・メッセージテンプレートを登録する。各層では [LoggerExtensions.cs](../../Utils/LoggerExtensions.cs) の `WriteLog` 拡張メソッドを使用し、呼び出し側は **EventId とテンプレート内のプレースホルダー順に並べた引数**を渡す。例外を記録する場合は例外を別引数として渡す。ログ本文を呼び出し側で組み立てず、テンプレートと値を分離した構造化ログとして記録する。

`WriteLog` は EventId から定義を取得し、定義がない場合や引数の数が一致しない場合は警告ログを出して対象ログを出力しない。定義されたログレベルが現在無効な場合は、引数検証・出力を行わず終了する。メッセージテンプレートは LogConstant に定義した固定文字列のみを使用する。

| レベル | 出力する箇所 |
|---|---|
| Debug | Controller・Service・Repository の開始、内部経過、分岐結果、早期リターンを含む終了。想定内の入力不正や該当データなしも含む |
| Information | HTTP リクエストの開始・終了、クライアント切断による中断 |
| Warning | ログ定義が存在しない、引数の数が不一致など、ログ出力機構内の不整合。処理を継続できる異常 |
| Error | 明示的な例外送出・再送出の直前と、未処理例外を受けた共通例外ハンドラ |

明示的な `throw` と再送出の `throw;` の直前に、判断理由や識別子を Error で記録する。未処理例外は [GlobalExceptionHandler](../../Handlers/GlobalExceptionHandler.cs) で例外詳細を一度記録する。各層でログ専用の `catch` や `try-finally`、終了結果を保持する `outcome` は設けない。例外が発生した経路では、その層の完了イベントは出ない。例外を捕捉して処理を完結する場合は、その場で必要な情報を記録する。

### イベント一覧

EventId はログイベントの種類を表す。割り当て済みの ID は変更・再利用しない。以下は [LogConstant.cs](../../Constants/LogConstant.cs) に定義されたイベントの一覧。

| EventId | レベル | 記録する処理 |
|---|---|---|
| 1001 | Information | HTTP リクエスト開始。Method、Path |
| 1002 | Information | HTTP リクエスト正常終了。StatusCode、ElapsedMs |
| 1003 | Debug | MVC モデル検証失敗。Action |
| 1004 | Information | クライアント切断・リクエスト中断。StatusCode、HasStarted、ElapsedMs |
| 1005 | Error | リクエスト処理中の例外伝搬。StatusCode、HasStarted、ElapsedMs |
| 1006 | Error | 応答生成時にリクエスト ID を取得できない |
| 2001～2007 | Debug | 動画情報取得・動画配信 Controller の開始、入力検証、該当データなし、終了 |
| 2008 / 2009 | Debug | 戦闘状態取得 Controller の開始・終了。BattleId、Revision、結果種別 |
| 2010 | Error | 戦闘状態取得 Controller の戻り値不正 |
| 2011 / 2012 | Debug | グループ手番遷移 Controller の開始・終了。BattleId、GroupId、Revision、結果種別 |
| 2013 | Error | グループ手番遷移 Controller の戻り値不正 |
| 2014 | Error | ラウンド進行 Controller の戻り値不正 |
| 2015 / 2016 | Debug | ラウンド進行 Controller の開始・終了。BattleId、Revision、結果種別 |
| 3001～3005 | Debug / Error | 動画情報取得 Service の開始、配信先 URL 生成、生成失敗、終了、動画なし |
| 3006～3010 | Debug / Error | 戦闘状態取得 Service の開始、Revision 確認、レスポンス変換、終了、失敗 |
| 3011 | Debug | グループ手番遷移 Service の開始。BattleId、GroupId、要求 Revision |
| 3012 | Debug | グループ手番遷移の拒否・取消完了。結果種別、理由 |
| 3013 | Debug | グループの行動状態更新。開始・終了の別 |
| 3014 | Debug | グループ手番遷移の確定完了。更新後 Revision |
| 3015 | Error | グループ手番遷移 Service の例外。BattleId、GroupId、要求 Revision |
| 3016 | Debug | グループ状態の更新件数が 0 件のため操作を取消 |
| 3017 | Debug | ラウンド進行 Service の開始 |
| 3018 | Debug | ラウンド進行の拒否 |
| 3019 | Debug | ラウンド進行の完了。更新前後のラウンド、Revision |
| 3020 | Error | ラウンド進行 Service の例外 |
| 4001 / 4002 | Debug | 動画情報 Repository の検索開始・完了 |
| 4003 | Error | DB 接続文字列の未設定 |
| 4004 / 4005 | Debug | 戦闘情報の取得開始・完了 |
| 4006～4008 | Debug | 戦闘情報のラウンド更新、Revision 更新、ラウンド設定の開始 |
| 4009 | Debug | 戦闘情報の更新 SQL 完了。操作名、BattleId、更新件数 |
| 4010 / 4011 | Error | 戦闘情報更新時のトランザクション未開始 / 更新件数不正 |
| 4012 / 4013 | Debug | キャラクタ単件取得の開始・完了 |
| 4014 / 4015 | Debug | グループ所属キャラクタ一覧取得の開始・完了 |
| 4016 / 4017 | Debug | グループ単件取得の開始・完了 |
| 4018 / 4019 | Debug | 戦闘所属グループ一覧取得の開始・完了 |
| 4020～4022 | Debug | グループ行動状態の遷移、復元、初期化の開始 |
| 4023～4025 | Debug | 復元対象の検証完了、行動状態復元 SQL 完了、グループ更新完了 |
| 4026 / 4027 | Error | グループ更新時のトランザクション未開始 / 更新件数不正 |
| 4028 / 4029 | Error | 復元対象グループ ID 集合の不一致 / 復元先状態値不正または ACTIVE グループ複数 |
| 4030～4033 | Debug | DB トランザクション操作の開始、対象、完了、未破棄トランザクションの破棄開始 |
| 4034～4036 | Error | トランザクションの二重開始 / 未開始状態での操作 / 破棄済み TransactionManager の操作 |
| 4037～4039 / 4041 | Debug | キャラクタ効果の付与・操作・SQL 更新、および効果ターン更新 |
| 4040 | Error | キャラクタ効果更新時のトランザクション未開始 |
| 4042 / 4043 | Debug | フィールド効果の操作開始・SQL 更新完了 |
| 4044 | Error | フィールド効果更新時のトランザクション未開始 |
| 4045 | Debug | フィールド効果ターン更新 |
| 4046 / 4047 | Debug | 戦闘 Revision の取得開始・完了 |
| 4048 / 4049 | Debug | 戦闘状態の取得開始・完了。完了時は各要素の件数 |
| 4050 / 4051 | Error | 存在確認済み戦闘状態の取得失敗 / 戦闘状態取得時のトランザクション未開始 |
| 9001 | Error | 共通例外ハンドラでサーバーエラーと例外詳細を記録 |

想定内のクライアント切断は 1004（Information）で記録する。1005 は例外を再送出する異常終了のイベント。同一障害の送出元と共通例外ハンドラのログは `RequestId` で照合する。
 
### 調査例

同じ `RequestId` で絞り込んだ場合の、アプリケーション側の主なイベントを示す。内部処理の追跡には Debug が必要になる。

- **動画なし**　4002（Found が偽）→ 3005 → 3004 → 2004 → 2005 → 1002（404）。
- **URL 生成失敗**　3002 → 3003 → 9001 → 1002（500）。9001 の例外とスタックトレースを確認する。
- **入力不正**　GUID 変換失敗は 1003 → 1002（400）。空の GUID は 2001 → 2002 → 2005 → 1002（400）。

### エラーメール通知
Error/Fatal をリクエスト単位で集約し、終了時に一通を非同期送信する。リクエスト外は個別通知。既存ログは変更しない。既定では無効。環境変数 `ErrorEmail__Enabled=true`、`ErrorEmail__Host`、`ErrorEmail__Port`（既定587）、`ErrorEmail__From`、`ErrorEmail__To`、`ErrorEmail__Username`、`ErrorEmail__Password` を設定する。SMTPはSTARTTLSを使用する。認証情報はコミットしない。メールにはログ本文と例外詳細が含まれるため機密情報をログに出さないこと。メモリキューは256件、各リクエスト50イベント、各イベント16000文字まで。満杯時は通知を破棄し、送信失敗時は標準エラーに記録する。再送・永続化は行わないため停止時に未送信通知が失われる場合がある。
