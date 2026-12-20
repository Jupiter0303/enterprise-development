using System.Net.Http.Json;
using System.Text.Json;

namespace Museum.Client.Services;


/// <summary>
/// Обобщённый сервис для обращения к rest api
/// </summary>
/// <param name="http">http-клиент для запросов к api</param>
public sealed class CrudApiService(HttpClient http)
{
    /// <summary>
    /// Получить список всех объектов ресурса
    /// </summary>
    /// <typeparam name="TDto">Тип объекта в ответе</typeparam>
    /// <param name="resource">Имя ресурса api, например visitor</param>
    public Task<List<TDto>> GetAllAsync<TDto>(string resource) =>
        GetAsync<List<TDto>>($"api/{resource}");

    /// <summary>
    /// Выполнить get-запрос и десериализовать ответ
    /// </summary>
    /// <typeparam name="T">Тип результата</typeparam>
    /// <param name="url">Адрес запроса относительно адреса api</param>
    /// <exception cref="ApiException">Сервер вернул ошибку или пустой ответ</exception>
    public async Task<T> GetAsync<T>(string url)
    {
        using var response = await http.GetAsync(url);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<T>(ApiJson.Options)
            ?? throw new ApiException("Сервер вернул пустой ответ", response.StatusCode);
    }

    /// <summary>
    /// Создать объект
    /// </summary>
    /// <typeparam name="TDto">Тип отправляемого объекта</typeparam>
    /// <param name="resource">Имя ресурса api</param>
    /// <param name="dto">Данные нового объекта</param>
    public async Task CreateAsync<TDto>(string resource, TDto dto)
    {
        using var response = await http.PostAsJsonAsync($"api/{resource}", dto, ApiJson.Options);
        await EnsureSuccessAsync(response);
    }

    /// <summary>
    /// Обновить объект
    /// </summary>
    /// <typeparam name="TDto">Тип отправляемого объекта</typeparam>
    /// <param name="resource">Имя ресурса api</param>
    /// <param name="id">id объекта</param>
    /// <param name="dto">Новые данные объекта</param>
    public async Task UpdateAsync<TDto>(string resource, int id, TDto dto)
    {
        using var response = await http.PutAsJsonAsync($"api/{resource}/{id}", dto, ApiJson.Options);
        await EnsureSuccessAsync(response);
    }

    /// <summary>
    /// Удалить объект
    /// </summary>
    /// <param name="resource">Имя ресурса api</param>
    /// <param name="id">id объекта</param>
    public async Task DeleteAsync(string resource, int id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        await EnsureSuccessAsync(response);
    }

    /// <summary>
    /// Проверить упешность ответа
    /// при ошибке берёт текст из полей detail или title тела ответа
    /// </summary>
    /// <param name="response">Ответ сервера</param>
    /// <exception cref="ApiException">Ответ с кодом ошибки</exception>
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