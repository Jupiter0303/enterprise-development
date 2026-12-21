# Лабораторная работа №4 — «Инфраструктура»

**Студент:** Лошманкин Александр  
**Группа:** 6411  
**Вариант:** 11  
**Предметная область:** Музей

**Стек:** .NET 10, ASP.NET Core Web API, Entity Framework Core, MySQL, NATS JetStream, Bogus, Polly, .NET Aspire, Docker, Scalar (OpenAPI), JWT.

## Описание проекта

Реализация серверного приложения REST API для предметной области «Музей» с отдельным сервисом генерации данных и передачей контрактов через брокер сообщений **NATS JetStream**.

В рамках четвёртой лабораторной работы добавлены:

- приложение-генератор билетов (`Bogus`) с отправкой пакетов в NATS;
- консьюмер на стороне API, сохраняющий полученные пакеты в MySQL;
- ретраи при подключении к брокеру и публикации (`Polly` + встроенный реконнект NATS-клиента);
- оркестрация MySQL, NATS, NUI, генератора и API через **.NET Aspire**;
- JWT-аутентификация для HTTP-эндпоинтов.

### Архитектура и слои

- `Museum.Domain` - доменные сущности (`Visitor`, `Exhibition`, `Excursion`, `Ticket`), интерфейсы и `DataSeeder`.
- `Museum.Application.Contracts` - DTO, интерфейсы сервисов, контракты JWT (`LoginRequest`, `TokenResponse`, `ITokenService`).
- `Museum.Application` - бизнес-логика (CRUD-сервисы, аналитика, маппинг, `TokenService`, `ReceiveTickets`).
- `Museum.Infrastructure.InMemory` - репозитории для хранения в оперативной памяти.
- `Museum.Infrastructure.EfCore` - `MuseumDbContext`, EF Core-репозитории, миграции.
- `Museum.Infrastructure.Nats` - durable-консьюмер `MuseumNatsConsumer` (Ack/Nak/Term, `IServiceScopeFactory`), настройки и DI-расширение.
- `Museum.Generator` - библиотека генерации (`TicketGenerator`, `TicketGeneratorService`, `IProducerService`, `GeneratorOptions`).
- `Museum.Generator.Nats` - Worker-хост продюсера (`MuseumNatsProducer`): публикация в JetStream, ретраи Polly.
- `Museum.Api` - контроллеры, JWT-аутентификация, обработка исключений, подключение консьюмера.
- `Museum.AppHost` и `Museum.ServiceDefaults` - оркестрация в Aspire, телеметрия и health checks.
- `Museum.Domain.Tests`, `Museum.Application.Tests`, `Museum.IntegrationTests` - тесты.

## Реализованный функционал

### 1. Генератор и передача контрактов

- `Museum.Generator.Nats` генерирует случайные билеты (`TicketCreateUpdateDto`) через **Bogus** и отправляет их пакетами в NATS JetStream.
- Стрим `museum` и сабджект `museum.tickets` создаются при первой публикации.
- Генератор не ссылается на серверные проекты, кроме `Museum.Application.Contracts`.
- Настроены ретраи: `RetryOnInitialConnect` у клиента NATS и политика **Polly** (до 10 попыток, экспоненциальная задержка, джиттер) с пересозданием стрима при сбое.

### 2. Приём и сохранение в БД

- `MuseumNatsConsumer` читает сообщения durable-консьюмером `museum-tickets-receiver`.
- Успешная обработка - `Ack`, битый JSON - `Term` (без повторов), временная ошибка - `Nak` с задержкой.
- На каждое сообщение создаётся отдельный DI-scope для `ITicketService`.
- `ITicketService.ReceiveTickets` сохраняет валидные билеты, пропускает билеты с несуществующими `ExcursionId` / `VisitorId` и пробрасывает инфраструктурные ошибки для `Nak`.

### 3. Аутентификация

- `POST /api/auth/login` выдаёт JWT по логину/паролю администратора (`admin/admin` в dev-конфигурации через `AppHost`).
- Токен подписывается HS256, проверяются `Issuer`, `Audience`, срок и подпись.
- CRUD и аналитика закрыты атрибутом `[Authorize]`; логин и `/health` открыты.

### 4. CRUD и аналитика

CRUD-операции и 5 аналитических запросов из ЛР1 сохранены и защищены JWT:

- `GET /api/Analytics/top-exhibitions`
- `GET /api/Analytics/min-visitors-excursions`
- `GET /api/Analytics/theme-statistics`
- `GET /api/Analytics/excursions-in-hall`
- `GET /api/Analytics/visitors-by-excursion/{id}`

## Запуск приложения

### Предварительные требования

- **.NET 10 SDK**
- **Docker Desktop**

### Запуск через Aspire

Выполните команды из корневой папки решения:

```bash
dotnet restore Museum.slnx
dotnet run --project Museum.AppHost
```

После запуска:

1. Aspire поднимет `mysql`, `museum-nats`, `museum-nui`, `museum-generator` и `api`.
2. В **Aspire Dashboard** дождитесь статуса `Running` у всех ресурсов.
3. **NATS NUI:** `http://localhost:31311` (host `museum-nats`, port `4222`, user/password `museum`).
4. **API / Scalar:** откройте ссылку `api` из дашборда и добавьте `/scalar`.

Для проверки API:

- `GET /api/visitor` без токена → `401`.
- `POST /api/auth/login` с телом запроса:

```json
{
  "username": "admin",
  "password": "admin"
}
```

В ответе будет получен `accessToken`.

С заголовком `Authorization: Bearer <token>` защищённые эндпоинты возвращают `200`.

### Режим In-Memory

В `Museum.Api/appsettings.json` установите:

```json
{
  "Storage": {
    "Provider": "InMemory"
  }
}
```

После этого запустите API без Aspire.

## Тестирование

- `Museum.Domain.Tests` - аналитика и LINQ-запросы из ЛР1.
- `Museum.Application.Tests` - тесты `ReceiveTickets` (валидный батч, пропуск билета с несуществующим посетителем, проброс инфраструктурной ошибки).
- `Museum.IntegrationTests` - поднимают тестовый AppHost без генератора и NUI; проверяют CRUD, БД, аналитику и JWT. Фикстура логинится под администратором и подставляет `Bearer`-токен в `HttpClient`.

Запуск всех тестов:

```bash
dotnet test Museum.slnx
```

## CI/CD

При пуше и создании Pull Request GitHub Actions выполняет сборку (`-p:AspireUseCliBundle=false`) и прогоняет все тесты, включая интеграционные.