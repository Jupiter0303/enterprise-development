using Bogus;
using Microsoft.Extensions.Options;
using Museum.Application.Contracts.Tickets;
using Museum.Shared.Enums;
using System.Diagnostics;


namespace Museum.Generator;

public class TicketGenerator
{
    private readonly GeneratorOptions _options;
    private readonly Faker<TicketCreateUpdateDto> _faker;

    public TicketGenerator(IOptions<GeneratorOptions> options)
    {
        _options = options.Value;

        _faker = new Faker<TicketCreateUpdateDto>()
            .CustomInstantiator(f =>
            {
                var type = f.PickRandom<TicketType>();
                return new TicketCreateUpdateDto
                {
                    VisitorId = f.Random.Int(1, _options.MaxVisitorId),
                    ExcursionId = f.Random.Int(1, _options.MaxExcursionId),
                    Type = type,
                    Price = type switch
                    {
                        TicketType.Adult => f.Finance.Amount(500, 700, 0),
                        TicketType.Discounted => f.Finance.Amount(250, 450, 0),
                        _ => throw new UnreachableException()
                    }
                };
            });
    }

    public IList<TicketCreateUpdateDto> Generate(int count) => _faker.Generate(count);
}