# SecureLoginApp

Веб-приложение на ASP.NET Core MVC для регистрации и входа пользователей. Данные хранятся в PostgreSQL через Entity Framework Core; для аутентификации используются cookie, пароли сохраняются в виде хешей.

## Требования

- .NET SDK 10
- PostgreSQL
- Инструмент EF Core CLI (`dotnet-ef`), если нужно применить миграции

## Запуск

1. Создайте в PostgreSQL базу данных `SecureLoginDb` и подготовьте пользователя с доступом к ней.
2. Укажите строку подключения через переменную окружения. Например, в macOS/Linux:

   ```sh
   export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=SecureLoginDb;Username=postgres;Password=ваш-пароль'
   ```

   В PowerShell:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=SecureLoginDb;Username=postgres;Password=ваш-пароль'
   ```

3. Восстановите зависимости и примените миграции:

   ```sh
   dotnet restore
   dotnet ef database update
   ```

   Если команда `dotnet ef` не найдена, установите инструмент:

   ```sh
   dotnet tool install --global dotnet-ef --version 10.0.0
   ```

4. Запустите приложение:

   ```sh
   dotnet run
   ```

   Перейдите по адресу, указанному в выводе команды.

Не добавляйте реальные пароли или другие секреты в репозиторий. Строку подключения задавайте локально через переменную окружения или используйте защищённое хранилище секретов в среде размещения.
