# Game Store API

REST API інтернет-магазину відеоігор на ASP.NET Core (.NET 10) з використанням Clean Architecture.

## Тема і відповідність ролей

| Роль у вимогах | Сутність | Опис |
|---|---|---|
| Main | `Game` | Гра: назва (унікальна), опис, дати створення/оновлення |
| Group | `Genre` | Жанр гри (унікальна назва) |
| Link | `GameGenre` | Зв'язок many-to-many між грою і жанром (складений ключ `GameId + GenreId`) |
| Attachment | `GameImage` | Зображення гри (обкладинка/скріншот) |
| Attributes | `GameDetails` | Розробник, рік випуску, ціна; зберігається в колонці `jsonb` |

## Ендпоінти

| Метод | Маршрут | Опис |
|---|---|---|
| POST | `/genres` | Створити жанр |
| GET | `/genres/{id}` | Отримати жанр за id |
| GET | `/games` | Список ігор із жанрами |
| POST | `/games` | Створити гру з жанрами і характеристиками |
| PUT | `/games` | Оновити гру і ресинхронізувати жанри (в одній транзакції) |
| DELETE | `/games/{id}` | Видалити гру (зв'язки і зображення видаляються каскадно) |
| POST | `/games/{id}/images` | Завантажити зображення (`multipart/form-data`) |

## Технології

- ASP.NET Core controllers, .NET 10
- MediatR 12 (CQRS), FluentValidation, LanguageExt (`Option`, `Either`)
- EF Core + PostgreSQL (Npgsql), code-first міграції, snake_case
- Swagger UI
- xUnit, WebApplicationFactory, Testcontainers.PostgreSql, FluentAssertions

## Структура

```
src/
  Domain/          сутності, строго типізовані id, value object
  Application/     команди, обробники, валідатори, інтерфейси, помилки
  Infrastructure/  DbContext, конфігурації, міграції, репозиторії, сервіси
  Api/             контролери, DTO, фільтри, мапінг помилок у HTTP
tests/
  Api.Tests.Integration/  інтеграційні тести
  Tests.Common/           тестова фабрика, базовий клас, тестові дублери
  Tests.Data/             фабрики тестових даних
```

## Запуск локально

Потрібно: .NET 10 SDK і Docker.

1. Запустити PostgreSQL:
   ```bash
   docker compose up -d
   ```
2. Запустити API (міграції застосовуються автоматично при старті):
   ```bash
   dotnet run --project src/Api
   ```
3. Відкрити Swagger: `http://localhost:<порт>/swagger` (порт показується в консолі).

Рядок підключення знаходиться в `src/Api/appsettings.Development.json` (лише локальні значення для розробки).

## Запуск тестів

Потрібен запущений Docker (окремий PostgreSQL для тестів піднімається автоматично через Testcontainers):

```bash
dotnet test
```