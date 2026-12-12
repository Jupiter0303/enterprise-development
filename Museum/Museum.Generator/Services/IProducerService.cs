using Museum.Application.Contracts.Tickets;

namespace Museum.Generator.Services;

public interface IProducerService
{
    public Task SendAsync(IList<TicketCreateUpdateDto> batch, CancellationToken cancellationToken);
}