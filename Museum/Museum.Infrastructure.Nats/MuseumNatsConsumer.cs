using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Museum.Application.Contracts.Tickets;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;
using System.Text.Json;


namespace Museum.Infrastructure.Nats;

/// <summary>
/// Класс консьюмера
/// принимает батчи билетов из стрима JetStream 
/// и передаёт их в сервис билетов
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="scopeFactory">Фабрика областей видимости</param>
/// <param name="options">Настройки консьюмера</param>
/// <param name="logger">Логгер</param>
public class MuseumNatsConsumer(
    INatsConnection connection,
    IServiceScopeFactory scopeFactory,
    IOptions<NatsConsumerOptions> options,
    ILogger<MuseumNatsConsumer> logger) : BackgroundService
{
    private const long UnlimitedDeliveries = -1;

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var retryDelay = TimeSpan.FromSeconds(options.Value.RetryDelaySeconds);

        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(ct);
                logger.LogWarning("Чтение из стрима неожиданно завершилось, перезапуск через {Delay}",
                    retryDelay);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Стрим или брокер недоступен, повтор через {Delay}", retryDelay);
            }

            await Task.Delay(retryDelay, ct);
        }
    }

    /// <summary>
    /// Создать durable-консьюмер и прочитать сообщения пока не прервётся поток
    /// </summary>
    /// <param name="ct">Токен отмены</param>
    private async Task ConsumeAsync(CancellationToken ct)
    {
        var settings = options.Value;
        var context = connection.CreateJetStreamContext();

        var consumer = await context.CreateOrUpdateConsumerAsync(
            settings.StreamName,
            new ConsumerConfig(settings.ConsumerName)
            {
                FilterSubject = settings.SubjectName,
                AckPolicy = ConsumerConfigAckPolicy.Explicit,
                AckWait = TimeSpan.FromSeconds(settings.AckWaitSeconds),
                MaxDeliver = UnlimitedDeliveries
            },
            ct);

        logger.LogInformation(
            "Консьюмер {Consumer} читает {Subject} из стрима {Stream}",
            settings.ConsumerName, settings.SubjectName, settings.StreamName);

        await foreach (var message in consumer.ConsumeAsync<byte[]>(cancellationToken: ct))
        {
            await HandleAsync(message, ct);
        }
    }

    /// <summary>
    /// Обработать одно сообщение
    /// если битое, то закрывается через Term,
    /// успешное подтверждается через Ack, 
    /// при временной ошибке откладывается через Nak
    /// </summary>
    /// <param name="message">Сообщение из JetStream</param>
    /// <param name="ct">Токен отмены</param>
    private async ValueTask HandleAsync(INatsJSMsg<byte[]> message, CancellationToken ct)
    {
        IList<TicketCreateUpdateDto> batch;
        try
        {
            if (message.Data is not { Length: > 0 } data)
            {
                throw new JsonException("Пустое сообщение");
            }

            batch = JsonSerializer.Deserialize<IList<TicketCreateUpdateDto>>(data) ?? [];
        }
        catch (JsonException ex)
        {
            logger.LogError(ex,
                "Сообщение закрыто, так как его из {Subject} не удалось разобрать",
                message.Subject);

            await message.AckTerminateAsync(cancellationToken: ct);
            return;
        }

        try
        {
            using var scope = scopeFactory.CreateScope();
            var ticketService = scope.ServiceProvider.GetRequiredService<ITicketService>();
            var saved = await ticketService.ReceiveTickets(batch);

            await message.AckAsync(cancellationToken: ct);
            logger.LogInformation(
                "Обработан пакет из {Count} контрактов, сохранено {Saved}",
                batch.Count, saved);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            var delay = TimeSpan.FromSeconds(options.Value.RetryDelaySeconds);
            logger.LogError(ex,
                "Не удалось обработать пакет, повторная доставка через {Delay}",
                delay);

            await message.NakAsync(new AckOpts { NakDelay = delay }, ct);
        }
    }
}