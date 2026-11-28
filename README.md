# Soul Of Seoul

A Persian-language music catalog built with ASP.NET Core 8 MVC. The application combines album and artist discovery, downloadable music with embedded metadata, expiring stories, account management, and an administrative dashboard.

**Developer:** Abdolreza-kalantari

**Resume feature list:** [PROJECT_FEATURES.txt](PROJECT_FEATURES.txt)

## Features

- Album and artist browsing with categorized home-page collections.
- Audio downloads with ID3 metadata and album artwork.
- FTP-backed media storage and WebP image processing.
- Expiring image/video stories with scheduled Hangfire cleanup.
- Registration, JWT cookie authentication, refresh sessions, email verification, and password recovery.
- Contact management, automated emails, admin dashboards, and application logs.

## Architecture

| Project | Responsibility |
| --- | --- |
| `SoulOfSeoul.Domain` | Entities, enums, and business rules |
| `SoulOfSeoul.Application` | Use cases, DTOs, interfaces, and service implementations |
| `SoulOfSeoul.Infrastructure` | EF Core, SQL Server, email, FTP, image processing, and migrations |
| `SoulOfSeoul.WebApp` | MVC controllers, Razor views, authentication, and middleware |

## Technology stack

C#, ASP.NET Core 8, Entity Framework Core 8, SQL Server, Hangfire, JWT, BCrypt, MailKit, FluentFTP, ImageSharp, TagLibSharp, Bootstrap, and jQuery. Node.js is not required.

## Requirements

- .NET 8 SDK or a newer compatible SDK; the solution uses the `.slnx` format.
- SQL Server LocalDB or SQL Server.
- A valid SixLabors ImageSharp license.
- SMTP and FTP services for email and media features.
- The `dotnet-ef` CLI tool, restored locally from `.config/dotnet-tools.json`.

## Configuration

Copy the placeholder configuration and replace every `<PLACEHOLDER>` before running the application:

```powershell
Copy-Item SoulOfSeoul.WebApp/appsettings.Development.example.json SoulOfSeoul.WebApp/appsettings.Development.json
```

| Placeholder | Purpose |
| --- | --- |
| `<SQL_SERVER>`, `<DATABASE_NAME>`, `<SQL_USERNAME>`, `<SQL_PASSWORD>` | Application and Hangfire database access |
| `<GENERATE_AT_LEAST_32_RANDOM_BYTES>` | JWT signing secret |
| `<SMTP_HOST>`, `<SMTP_USERNAME>`, `<SMTP_PASSWORD>`, `<SENDER_EMAIL>` | Email delivery |
| `<FTP_HOST>`, `<FTP_USERNAME>`, `<FTP_PASSWORD>` | Media storage |
| `<MEDIA_DOMAIN>` | Public base URL for uploaded media |

For SQL Server LocalDB, a trusted local connection string can be used instead of SQL username/password values. Never commit real credentials. Local configuration, build output, IDE state, and `sixlabors.lic` are excluded by `.gitignore`.

Place your ImageSharp license at the repository root as `sixlabors.lic`, or provide it through the `SixLaborsLicenseKey` MSBuild property. The license key is intentionally not included in this repository.

## Run locally

From the repository root:

```powershell
dotnet restore SoulOfSeoul.slnx
dotnet tool restore
dotnet build SoulOfSeoul.slnx --configuration Release
dotnet ef database update --project SoulOfSeoul.Infrastructure --startup-project SoulOfSeoul.WebApp
dotnet run --project SoulOfSeoul.WebApp --launch-profile https
```

The HTTPS profile uses `https://localhost:7073` (and redirects HTTP traffic from port 7003). Configure `AppSettings:FrontendBaseUrl` to match the URL used in verification and password-reset links. No administrator is created by public registration; provision an admin account by assigning the `admin` role to a verified user in the database.

## Security

- Passwords are hashed with BCrypt; refresh tokens are randomly generated, stored hashed, and rotated.
- Authentication cookies are `HttpOnly`, `Secure`, and `SameSite=Strict`; login, registration, recovery, and refresh endpoints are rate-limited.
- Administrative endpoints and the Hangfire dashboard require administrator roles; cookie-authenticated state-changing forms validate anti-forgery tokens.
- Rate limiting, HTTPS redirection, and HSTS outside development are enabled.
- Real secrets belong in environment variables, a secret manager, or ignored local configuration—not source control.

Before production deployment, restrict `AllowedHosts`, use a secret manager, restrict dashboard network access, use encrypted database connections, and rotate any credentials previously stored in configuration files. Additional hardening should include account lockout, verified-email login enforcement, atomic refresh-token rotation, outbound media URL allowlisting, and SFTP/FTPS. No automated test suite is currently included.
