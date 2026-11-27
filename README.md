# SecureLoginApp

An ASP.NET Core MVC web application for user registration and login. Data is stored in PostgreSQL using Entity Framework Core. Authentication uses cookies, and passwords are stored as hashes.

## Requirements

- .NET SDK 10
- PostgreSQL
- EF Core CLI (`dotnet-ef`) to apply migrations

## Getting Started

1. Create a PostgreSQL database named `SecureLoginDb` and configure a user with access to it.
2. Set the connection string using an environment variable. For example, on macOS/Linux:

   ```sh
   export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=SecureLoginDb;Username=postgres;Password=your-password'
   ```

   In PowerShell:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=SecureLoginDb;Username=postgres;Password=your-password'
   ```

3. Restore dependencies and apply the database migrations:

   ```sh
   dotnet restore
   dotnet ef database update
   ```

   If the `dotnet ef` command is not available, install the tool:

   ```sh
   dotnet tool install --global dotnet-ef --version 10.0.0
   ```

4. Run the application:

   ```sh
   dotnet run
   ```

   Open the URL shown in the command output.

Do not commit real passwords or other secrets to the repository. Set the connection string locally through an environment variable, or use a secure secrets store in your hosting environment.

## Security Review

The review found no SQL injection in the inspected data-access paths: queries use Entity Framework Core LINQ rather than raw SQL. Razor's default output encoding is used. It did identify inconsistent password validation between registration and login, logout accessible through a GET request, and user-enumeration risks through registration responses and login timing.

The fixes aligned password validation for registration and login, added a four-character minimum, changed logout to a POST action with anti-forgery validation, made registration responses generic, and added dummy password-hash verification for unknown usernames to reduce timing differences. The four-character minimum is intentionally noted here; use a stronger policy for production.

Copilot assisted by tracing the validation and authentication flows, reviewing database query and output handling, implementing the requested fixes, and running the available build and checks. The review also noted remaining hardening work: explicit anti-forgery validation for login and registration, login rate limiting, and not relying on the incomplete XSS input blacklist as the primary defense; context-appropriate output encoding should remain the protection against XSS. The build reported moderate- and high-severity NuGet advisories for the transitive `System.Security.Cryptography.Pkcs` 9.0.0 dependency; that dependency still needs review or an update.
