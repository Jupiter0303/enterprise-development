using System.Net.Http.Json;
using System.Text.Json;

namespace Museum.Client.Services;


public sealed class CrudApiService(HttpClient http)
{
    public Task<List<TDto>> GetAllAsync<TDto>(string resource) =>
        GetAsync<List<TDto>>($"api/{resource}");

    public async Task<T> GetAsync<T>(string url)
    {
        using var response = await http.GetAsync(url);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<T>(ApiJson.Options)
            ?? throw new ApiException("Сервер вернул пустой ответ", response.StatusCode);
    }

    public async Task CreateAsync<TDto>(string resource, TDto dto)
    {
        using var response = await http.PostAsJsonAsync($"api/{resource}", dto, ApiJson.Options);
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateAsync<TDto>(string resource, int id, TDto dto)
    {
        using var response = await http.PutAsJsonAsync($"api/{resource}/{id}", dto, ApiJson.Options);
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteAsync(string resource, int id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"Ошибка {(int)response.StatusCode} {response.ReasonPhrase}";
        try
        {
            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var name in new[] { "detail", "title" })
                {
                    if (doc.RootElement.TryGetProperty(name, out var prop)
                        && prop.ValueKind == JsonValueKind.String
                        && !string.IsNullOrWhiteSpace(prop.GetString()))
                    {
                        message = prop.GetString()!;
                        break;
                    }
                }
            }
        }
        catch (JsonException)
        {
            // тело ответа не json - оставляем общее сообщение
        }

        throw new ApiException(message, response.StatusCode);
    }
}