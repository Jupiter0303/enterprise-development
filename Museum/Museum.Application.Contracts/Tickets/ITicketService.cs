using Museum.Application.Contracts.Common;


namespace Museum.Application.Contracts.Tickets;

/// <summary>
/// Интерфейс сервиса для работы с билетами
/// </summary>
public interface ITicketService : ICrudService<TicketDto, TicketCreateUpdateDto>
{
    public Task<int> ReceiveTickets(IList<TicketCreateUpdateDto> dtos);
}