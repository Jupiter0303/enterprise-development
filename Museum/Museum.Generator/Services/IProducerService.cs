using Museum.Application.Contracts.Tickets;

namespace Museum.Generator.Services;

/// <summary>
/// Интерфейс отправки пакетов билетов
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправить пакет билетов
    /// </summary>
    /// <param name="batch">Батч билетов для отправки</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public Task SendAsync(IList<TicketCreateUpdateDto> batch, CancellationToken cancellationToken);
}