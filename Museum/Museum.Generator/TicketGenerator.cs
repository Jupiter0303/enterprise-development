using Bogus;
using Microsoft.Extensions.Options;
using Museum.Application.Contracts.Tickets;
using Museum.Shared.Enums;
using System.Diagnostics;

namespace Museum.Generator;

/// <summary>
/// Генератор тестовых данных билетов
/// </summary>
public class TicketGenerator
{
    private readonly GeneratorOptions _options;
    private readonly Faker<TicketCreateUpdateDto> _faker;

    /// <summary>
    /// Создать генератор билетов
    /// </summary>
    /// <param name="options">Настройки генерации</param>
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

    /// <summary>
    /// Сгенерировать указанное количество случайных билетов
    /// </summary>
    /// <param name="count">Количество билетов для генерации</param>
    /// <returns>Список сгенерированных билетов</returns>
    public IList<TicketCreateUpdateDto> Generate(int count) => _faker.Generate(count);
}