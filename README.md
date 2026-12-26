# Directory Service

## Урок 5. PostgreSQL и EF Core

Из корня проекта скопируй шаблон настроек и задай локальный пароль в `.env`.

```powershell
Copy-Item .env.example .env
docker compose up -d --wait postgres
dotnet tool restore --tool-manifest .config/dotnet-tools.json
```

Docker Compose читает `.env` самостоятельно. Для приложения и EF Core задай тот же пароль в текущем терминале PowerShell:

```powershell
$env:Database__Password = Read-Host "Пароль PostgreSQL из .env"
$infrastructure = "src/backend/DirectoryService/DirectoryService.Infrastructure.Postgres"
$web = "src/backend/DirectoryService/DirectoryService.Web"
dotnet ef database update --project $infrastructure --startup-project $web
docker compose exec postgres psql -U postgres -d directory_service -c '\dt'
dotnet run --project $web
```

Если меняешь имя базы, пользователя или порт, укажи те же значения в переменных
`Database__Database`, `Database__Username` и `Database__Port`. Полная строка
подключения `ConnectionStrings__DirectoryService` имеет приоритет над разделом
`Database`. Пароли в Git не хранятся.

Миграция `InitialCreate` создаёт три основных таблицы и две таблицы связей.
Адрес хранится в JSONB, даты — в UTC. Глубина вычисляется из пути. Ранг уникален
внутри подразделения, а проверка уникальности выполняется в конце транзакции,
чтобы ранги можно было переставлять. `docker compose down` сохраняет именованный
том. После повторного запуска таблицы и данные остаются.

`/health` показывает, что HTTP-приложение запущено. Схему БД проверяй через
`psql` после применения миграции.
