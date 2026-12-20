using System.Net.Http.Json;

namespace Museum.Client.Services;

public sealed class CrudApiService(HttpClient http)
{
    public async Task<List<TDto>> GetAllAsync<TDto>(string resource) =>
        await http.GetFromJsonAsync<List<TDto>>($"api/{resource}", ApiJson.Options) ?? [];

    public async Task<TDto?> GetByIdAsync<TDto>(string resource, int id) =>
        await http.GetFromJsonAsync<TDto>($"api/{resource}/{id}", ApiJson.Options);

    public async Task CreateAsync<TDto>(string resource, TDto dto)
    {
        using var response = await http.PostAsJsonAsync($"api/{resource}", dto, ApiJson.Options);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync<TDto>(string resource, int id, TDto dto)
    {
        using var response = await http.PutAsJsonAsync($"api/{resource}/{id}", dto, ApiJson.Options);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string resource, int id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        response.EnsureSuccessStatusCode();
    }
}