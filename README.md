# Project Management App

## Описание
Система управления проектами с трёхуровневой архитектурой и визардом создания проектов.

## Технологии
- Backend: .NET 8, Entity Framework Core Code First, SQLite
- Frontend: HTML5, CSS3, JavaScript (Vanilla JS), Bootstrap 5
- Тестирование: xUnit, Moq, FluentAssertions
- Другие пакеты: AutoMapper, Swashbuckle

## Архитектура
1. **DAL** (Data Access Layer) - доступ к данным, репозитории, EF Core
2. **BLL** (Business Logic Layer) - бизнес-логика, DTO, сервисы
3. **API** - Web API контроллеры, валидация
4. **Web** - статический фронтенд с визардом

### Требования
- .NET 8 SDK
- IDE (Visual Studio 2022, VS Code или JetBrains Rider)

### Шаги запуска
1. Клонировать репозиторий и открыть в командной строке
2. dotnet restore - Восстановить NuGet пакеты 
3. dotnet build - Сборка проекта
4. dotnet run --project ProjectManagementApp.API (Будет доступен по адресу: http://localhost:5192/swagger)
5. Откройте репозиторий заново и зпустите dotnet run --project ProjectManagementApp.Web (Frontend будет доступен по адресу: http://localhost:3000)