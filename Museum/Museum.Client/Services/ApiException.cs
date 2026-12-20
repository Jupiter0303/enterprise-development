using System.Net;

namespace Museum.Client.Services;

/// <summary>
/// Ошибка ответа серверного api
/// </summary>
/// <param name="message">Сообщение об ошибке, полученное от сервера</param>
/// <param name="status">http-статус ответа</param>
public sealed class ApiException(string message, HttpStatusCode status) : Exception(message)
{
    /// <summary>
    /// http-статус ответа
    /// </summary>
    public HttpStatusCode Status { get; } = status;
}