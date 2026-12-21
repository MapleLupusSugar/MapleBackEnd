using MapleBackEnd.Constants;

namespace MapleBackEnd.Models.Responses;

/// <summary>
/// 共通レスポンス生成を担当するインターフェース。
/// </summary>
public interface IResponseFactory
{
    /// <summary>
    /// API固有のデータを持たない成功レスポンスを作成する。
    /// </summary>
    /// <returns>成功レスポンス</returns>
    SuccessResponse CreateSuccess();

    /// <summary>
    /// 成功レスポンスを作成する。
    /// </summary>
    /// <typeparam name="T">API固有レスポンスデータの型</typeparam>
    /// <param name="data">レスポンス内部データ</param>
    /// <returns>成功レスポンス</returns>
    SuccessResponse<T> CreateSuccess<T>(T data);

    /// <summary>
    /// エラーレスポンスを作成する。
    /// </summary>
    /// <param name="errorDefinition">エラー定義パターン</param>
    /// <returns>エラーレスポンス</returns>
    ErrorResponse CreateError(ErrorDefinition errorDefinition);
}
