using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Museum.Generator.Services;

/// <summary>
/// Фоновая служба генерации и отправки батчей билетов
/// </summary>
/// <param name="generator">Генератор билетов</param>
/// <param name="producer">Продюсер</param>
/// <param name="options">Настройки генератора</param>
/// <param name="logger">Логгер</param>
public class TicketGeneratorService(
    TicketGenerator generator,
    IProducerService producer,
    IOptions<GeneratorOptions> options,
    ILogger<TicketGeneratorService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var sent = 0;

        while (sent < settings.PayLoadItems && !stoppingToken.IsCancellationRequested)
        {
            var count = Math.Min(settings.PayLoadItems - sent, settings.BatchSize);
            var batch = generator.Generate(count);

            await producer.SendAsync(batch, stoppingToken);
            sent += count;
            logger.LogInformation("Отправлен пакет из {Count} контрактов, всего отправлено {Sent} из {Limit}",
                count, sent, settings.PayLoadItems);

            if (sent < settings.PayLoadItems)
                await Task.Delay(TimeSpan.FromSeconds(settings.WaitSeconds));
        }

        logger.LogInformation("Отправка контрактов завершена, всего отправлено {Sent}", sent);
    }
}