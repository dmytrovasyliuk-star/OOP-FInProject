# Weapon Shop API

REST API для магазину зброї на ASP.NET Core (.NET 10) за принципами Clean Architecture, CQRS (MediatR), FluentValidation, LanguageExt та EF Core + PostgreSQL.

## Тема та мапінг ролей (Domain Mapping)

**Тема проєкту:** Магазин зброї (`WeaponShop`)

| Роль у вимогах | Сутність у проєкті | Опис |
|---|---|---|
| **Main entity** | `Weapon` | Зброя (`/weapons`): `Id`, `Title` (unique), `Description`, `CreatedAt`, `UpdatedAt`, `Specifications` |
| **Group entity** | `Category` | Категорія зброї (`/categories`): `Id`, `Name` (unique), `CreatedAt` |
| **Link entity** | `WeaponCategory` | Проміжна таблиця зв'язку багато-до-багатьох (`CategoryId` + `WeaponId`, складений первинний ключ) |
| **Attachment entity** | `WeaponImage` | Зображення зброї (`/weapons/{id}/images`): `Id`, `OriginalName`, `WeaponId` |
| **Attributes value object** | `WeaponSpecifications` | Характеристики зброї (`Caliber`, `WeightKg`, `BarrelLengthMm`, `Manufacturer`, `Capacity`), зберігаються у колонці `jsonb` |

## Структура рішення

```text
src/
├── Domain/          # Сутності, типізовані ID (record), Value Objects
├── Application/     # CQRS команди, обробники, валідатори, PipelineBehavior, помилки, інтерфейси
├── Infrastructure/  # EF Core DbContext, конфігурації, репозиторії, сервіси (сповіщення, файлове сховище)
└── Api/             # Контролери, DTO, мапінг помилок, обробка валідації, Program.cs
```

## Локальний запуск API

1. Переконайтеся, що запущено PostgreSQL (налаштування підключення у `src/Api/appsettings.json` -> `ConnectionStrings:DefaultConnection`).
2. Відновіть залежності та створіть початкову міграцію (якщо ще не створена):
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/Api
   ```
3. Запустіть API:
   ```bash
   dotnet run --project src/Api
   ```
4. У режимі `Development` документація OpenAPI + Swagger UI доступна за адресою `/swagger`.

## Запуск інтеграційних тестів

Інтеграційні тести автоматично піднімають ізольований контейнер PostgreSQL 17 через Testcontainers та підміняють сервіси сповіщень і файлового сховища на тестові дублікати в пам'яті. Локально запущена база для цього не потрібна.

### Вимоги
- Встановлений .NET 10 SDK
- Запущений Docker Desktop

### Команда запуску
dotnet test