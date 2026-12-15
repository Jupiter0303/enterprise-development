using Microsoft.Extensions.Logging.Abstractions;
using Museum.Application.Contracts.Tickets;
using Museum.Application.Services;
using Museum.Domain;
using Museum.Domain.Data;
using Museum.Infrastructure.InMemory;
using Museum.Shared.Enums;

namespace Museum.Application.Tests;

public class TicketServiceTests
{
    [Fact]
    public async Task ReceiveTickets_WhenAllReferencesExist_SavesAllTickets()
    {
        var (service, tickets) = CreateService();

        var saved = await service.ReceiveTickets([CreateDto(1, 1), CreateDto(2, 2)]);

        Assert.Equal(2, saved);
        Assert.Equal(2, (await tickets.ReadAll()).Count);
    }

    [Fact]
    public async Task ReceiveTickets_WhenVisitorNotFound_SkipsOnlyThatTicket()
    {
        var (service, tickets) = CreateService();

        var saved = await service.ReceiveTickets([CreateDto(1, 1), CreateDto(1, 999), CreateDto(2, 2)]);

        Assert.Equal(2, saved);
        Assert.Equal(2, (await tickets.ReadAll()).Count);
    }

    private static (TicketService Service, IRepository<Ticket> Tickets) CreateService(
        IRepository<Visitor>? visitors = null)
    {
        var seed = DataSeeder.Create();
        IRepository<Ticket> tickets = new InMemoryRepository<Ticket>([]);
        var service = new TicketService(
            tickets,
            new InMemoryRepository<Excursion>(seed.Excursions),
            visitors ?? new InMemoryRepository<Visitor>(seed.Visitors),
            NullLogger<TicketService>.Instance);
        return (service, tickets);
    }

    [Fact]
    public async Task ReceiveTickets_WhenRepositoryFails_PropagatesException()
    {
        var (service, tickets) = CreateService(new UnavailableRepository<Visitor>());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ReceiveTickets([CreateDto(1, 1)]));

        Assert.Empty(await tickets.ReadAll());
    }
    private static TicketCreateUpdateDto CreateDto(int excursionId, int visitorId) => new()
    {
        ExcursionId = excursionId,
        VisitorId = visitorId,
        Type = TicketType.Adult,
        Price = 500m
    };

    private sealed class UnavailableRepository<TEntity> : IRepository<TEntity>
        where TEntity : class, IEntity
    {
        public Task<TEntity> Create(TEntity entity) => throw Failure();
        public Task<TEntity?> Read(int id) => throw Failure();
        public Task<IList<TEntity>> ReadAll() => throw Failure();
        public Task<TEntity?> Update(TEntity entity) => throw Failure();
        public Task<bool> Delete(int id) => throw Failure();

        private static InvalidOperationException Failure() => new("Хранилище недоступно");
    }

}