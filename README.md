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

Copilot's security review found no SQL injection in the inspected Entity Framework Core queries and confirmed Razor's default output encoding, but identified inconsistent password validation, GET-based logout, account-enumeration and timing risks, and an unreliable XSS input blacklist. Copilot traced the authentication flow, aligned password validation (including a four-character minimum), changed logout to POST with anti-forgery validation, made registration responses generic, added dummy hash checks for unknown users, and ran the available build and checks. Remaining concerns include stronger password requirements, anti-forgery validation on login and registration, login rate limiting, and moderate/high NuGet advisories for the transitive `System.Security.Cryptography.Pkcs` 9.0.0 dependency.
