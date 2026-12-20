using Microsoft.AspNetCore.Components;
using Museum.Client.Services;

namespace Museum.Client.Pages;

public abstract class ApiPage : ComponentBase
{
    protected string? Error { get; private set; }

    protected bool Busy { get; private set; }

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