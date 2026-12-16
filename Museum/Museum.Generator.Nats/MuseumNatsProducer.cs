using Microsoft.Extensions.Options;
using Museum.Application.Contracts.Tickets;
using Museum.Generator.Services;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;
using Polly;
using Polly.Retry;
using System.Text.Json;

namespace Museum.Generator.Nats;

/// <summary>
/// Продюсер
/// отправляет пакеты контрактов билетов в стрим JetStream
/// </summary>
/// <param name="connection">Подключение к NATS</param>
/// <param name="options">Настройки стрима и сабджекта</param>
/// <param name="logger">Логгер</param>
public class MuseumNatsProducer(
    INatsConnection connection,
    IOptions<NatsProducerOptions> options,
    ILogger<MuseumNatsProducer> logger) : IProducerService
{
    private bool _streamCreated = false;

    // в c# 14 field позволяет инициализировать поле при первом обращении к нему
    private ResiliencePipeline RetryPipeline => field ??= CreateRetryPipeline();

    /// <inheritdoc/>
    public async Task SendAsync(IList<TicketCreateUpdateDto> batch,
        CancellationToken ct)
    {
        var context = connection.CreateJetStreamContext();

        await RetryPipeline.ExecuteAsync(async ct =>
        {
            await EnsureStreamAsync(context, ct);

            var subject = options.Value.SubjectName;
            var payload = JsonSerializer.SerializeToUtf8Bytes(batch);
            var ack = await context.PublishAsync(subject, payload, cancellationToken: ct);

            if (ack?.Error is { } error)
            {
                throw new InvalidOperationException(
                            $"NATS отклонил батч: {error.Code} {error.Description}");
            }

            logger.LogInformation("Отправлен пакет из {Count} контрактов в {Subject} (номер: {Seq})",
                        batch.Count, subject, ack?.Seq);
        }, ct);
    }

    /// <summary>
    /// Создать стрим JetStream при первой отправке, если он ещё не создан
    /// </summary>
    /// <param name="context">Контекст JetStream</param>
    /// <param name="ct">Токен отмены</param>
    private async ValueTask EnsureStreamAsync(INatsJSContext context, CancellationToken ct)
    {
        if (_streamCreated)
            return;

        var settings = options.Value;
        await context.CreateOrUpdateStreamAsync(new StreamConfig(settings.StreamName,
            [settings.SubjectName])
        {
            Retention = StreamConfigRetention.Limits,
            Storage = StreamConfigStorage.File,
            Discard = StreamConfigDiscard.Old,
            NumReplicas = 1,
            MaxMsgs = 100_000,
            MaxAge = TimeSpan.FromHours(1)
        }, ct);

        _streamCreated = true;
        logger.LogInformation("Создан поток {Stream} с subject {Subject}", settings.StreamName, settings.SubjectName);
    }

    /// <summary>
    /// Создать политику повторных попыток отправки в NATS
    /// с экспоненциальной задержкой и джиттером
    /// </summary>
    /// <returns>Политика повторных попыток Polly</returns>
    private ResiliencePipeline CreateRetryPipeline() => new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions
        {
            MaxRetryAttempts = 10,
            Delay = TimeSpan.FromSeconds(2),
            MaxDelay = TimeSpan.FromSeconds(15),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            OnRetry = args =>
            {
                _streamCreated = false;
                logger.LogWarning(args.Outcome.Exception,
                    "Ошибка при отправке пакета в NATS. Попытка {AttemptNumber}, повтор через {RetryDelay}",
                    args.AttemptNumber + 1, args.RetryDelay);
                return default;
            }
        })
        .Build();
}