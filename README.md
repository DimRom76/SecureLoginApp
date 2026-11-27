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

