using System.Text.Json;
using System.Text.Json.Serialization;

namespace Museum.Client.Services;

/// <summary>
/// Настройки сериализации json, согласованные с серверным api
/// </summary>
public static class ApiJson
{
    /// <summary>
    /// Параметры сериализации: camelCase и перечисления в виде строк
    /// </summary>
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}