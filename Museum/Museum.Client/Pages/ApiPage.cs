using Microsoft.AspNetCore.Components;
using Museum.Client.Services;

namespace Museum.Client.Pages;

/// <summary>
/// Базовая страница
/// выполняет запросы к api с индикатором занятости
/// и показом ошибок
/// </summary>
public abstract class ApiPage : ComponentBase
{
    /// <summary>
    /// Текст ошибки последнего запроса, null если ошибки нет
    /// </summary>
    protected string? Error { get; private set; }

    /// <summary>
    /// Признак того, что запрос выполняется
    /// </summary>
    protected bool Busy { get; private set; }

    /// <summary>
    /// Выполняет действие, обновляя индикатор занятости
    /// и сообщение об ошибке
    /// </summary>
    /// <param name="action">Действие, обращающееся к api</param>
    protected async Task RunAsync(Func<Task> action)
    {
        Error = null;
        Busy = true;

        try
        {
            await action();
        }
        catch (ApiException ex)
        {
            Error = ex.Message;
        }
        catch (HttpRequestException ex)
        {
            Error = $"Не удалось связаться с сервером: {ex.Message}";
        }
        finally
        {
            Busy = false;
        }
    }
}