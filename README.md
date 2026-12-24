# Portfolio — Dynamic Personal Portfolio Website

A production-ready personal portfolio for a .NET developer, built with **ASP.NET Core MVC (.NET 9)**.
Every piece of content on the public site — profile, skills, experience, education, projects,
certifications, social links and the resume — is managed from a secured admin panel and stored in
SQL Server. Nothing is hard-coded in the views.

---

## Table of contents

- [Features](#features)
- [Technology stack](#technology-stack)
- [Architecture](#architecture)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Database migrations](#database-migrations)
- [Seeded data and first login](#seeded-data-and-first-login)
- [Routes](#routes)
- [Resume generation](#resume-generation)
- [Logging](#logging)
- [Security](#security)
- [Deployment](#deployment)
  - [IIS](#deploy-to-iis)
  - [Azure App Service](#deploy-to-azure-app-service)
  - [Docker](#deploy-with-docker)
  - [SQL Server](#sql-server-setup)
- [Project structure](#project-structure)

---

## Features

### Public site

| Page | Route | Contents |
| --- | --- | --- |
| Home | `/` | Hero with profile image, name, title, summary, current role, download-resume and contact buttons, social links, featured skills, featured projects, stat counters |
| About | `/about` | Full biography, education timeline, certifications, social links |
| Skills | `/skills` | Skills grouped by category with proficiency levels and years of experience |
| Experience | `/experience` | Work history timeline, education and certifications |
| Projects | `/projects` | Paged, searchable project gallery |
| Project detail | `/projects/{slug}` | Description, tech stack, live and source links, gallery |
| Contact | `/contact` | Validated contact form with honeypot spam trap |
| Privacy | `/privacy` | Privacy statement |
| Resume | `/resume/download`, `/resume/preview` | PDF download and inline preview |

Additional behaviour: responsive Bootstrap 5 layout, SEO meta tags per page, friendly error
pages for 400/403/404/500, and an optional Google Analytics tag.

### Admin panel (`/admin`, sign-in required)

- **Dashboard** — content counts, unread message badge, recent activity.
- **Profile** — single-record editor for name, title, bio, contact details, profile image and
  resume file upload.
- **Skills** and **Skill categories** — full CRUD, ordering, featured flag.
- **Experience** — roles with company, employment type, date range, current-role flag, logo.
- **Education** — institutions, degrees, date ranges.
- **Projects** — CRUD with slug generation, status, featured flag, image upload, tech stack.
- **Certifications** — issuer, credential ID and URL, issue/expiry dates.
- **Social links** — platform, URL, icon, display order.
- **Messages** — inbox for contact submissions, read/unread, detail view, delete.
- **Settings** — site title, meta keywords, footer text, accent colour, Google Analytics ID, and
  toggles for the contact form and resume download.
- **Change password** — for the signed-in owner.

Every admin table has server-side **search, sorting and pagination** (10 rows per page), flash
messages for each action, and a confirmation prompt before delete.

---

## Technology stack

| Concern | Choice |
| --- | --- |
| Framework | ASP.NET Core MVC, .NET 9 |
| Language | C# 13 |
| Data access | Entity Framework Core 9 (SQL Server provider) |
| Database | SQL Server 2019+ / Azure SQL / LocalDB |
| Views | Razor with tag helpers |
| UI | Bootstrap 5, Bootstrap Icons, custom CSS3 |
| Client script | JavaScript, jQuery, jQuery Validation Unobtrusive |
| Authentication | ASP.NET Core Identity (cookie based) |
| PDF | QuestPDF |
| Logging | Serilog (console + rolling file) |

---

## Architecture

The solution is a single web project with clear internal layering. Dependencies point in one
direction: **Controllers → Services → Repositories → DbContext**. Controllers never touch
`DbContext`, and entities never reach a view.

```
Controllers / Areas.Admin.Controllers   HTTP concerns, model binding, redirects
        │  consumes ViewModels
ViewModels                              Per-screen shapes, validation attributes
        │
Services                                Business rules, validation, orchestration
        │  returns DTOs
DTOs                                    Read models handed to views and the PDF generator
        │
Repositories (+ Unit of Work)           Query composition, persistence
        │
Data (ApplicationDbContext)             EF Core mapping, migrations, seeding
```

Supporting folders:

- **Models/Entities** — persistence entities, all deriving from `BaseEntity`
  (`Id`, `CreatedAtUtc`, `UpdatedAtUtc`).
- **Models/Enums** — `SkillLevel`, `EmploymentType`, `ProjectStatus`.
- **Helpers** — slug generation, date-range formatting, paging (`PagedResult`, `PagerModel`),
  entity→DTO mapping, custom file-validation attributes, and the DI composition root.
- **Documents** — the QuestPDF resume layout.
- **wwwroot** — CSS, JS, images, client libraries, and the `uploads` folder.

`ContentServiceBase` and `AdminControllerBase` hold the behaviour every CRUD screen shares
(paging, flash messages, upload handling), so a new managed entity is a small amount of new code.

---

## Getting started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server 2019 or later — Developer, Express, LocalDB, or Azure SQL
- Optional: `dotnet-ef` CLI — `dotnet tool install --global dotnet-ef`

### Run it

```bash
git clone <your-repo-url>
cd Portfolio

dotnet restore
dotnet user-secrets set "AdminUser:Password" "<a-strong-password>" --project Portfolio
dotnet ef database update --project Portfolio
dotnet run --project Portfolio
```

Then open <https://localhost:7125> (or <http://localhost:5259>).

> The application calls `Database.MigrateAsync()` on start-up, so `dotnet ef database update` is
> optional for local development — `dotnet run` alone will create and seed the database. Run the
> explicit command in environments where you want schema changes applied deliberately rather than
> at start-up.

---

## Configuration

`appsettings.json` holds the defaults; `appsettings.Development.json` overrides them locally.

```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": ""
  },
  "AdminUser": {
    "Email": "admin@portfolio.local",
    "FullName": "Portfolio Admin"
  }
}
```

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `AdminUser:Email` / `Password` / `FullName` | Owner account created on first run |
| `Serilog:*` | Sinks, levels and output templates |
| `AllowedHosts` | Host filtering |

**Never commit real credentials.** Set the SQL connection string and a unique initial admin password
before deploying a fresh installation. Development defaults to Windows LocalDB; override that connection
string for other SQL Server instances. Use user secrets locally and environment variables or Key Vault
in production:

```bash
dotnet user-secrets set "AdminUser:Password" "<a-strong-password>" --project Portfolio
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>" --project Portfolio
```

Environment-variable form (note the double underscore):

```
ConnectionStrings__DefaultConnection=Server=...;Database=PortfolioDb;...
AdminUser__Password=<a-strong-password>
```

### Connection string examples

```
# LocalDB
Server=(localdb)\MSSQLLocalDB;Database=PortfolioDb;Trusted_Connection=True;MultipleActiveResultSets=True

# Local named instance
Server=.\SQLEXPRESS;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True

# SQL authentication
Server=tcp:localhost,1433;Database=PortfolioDb;User Id=portfolio_app;Password=<password>;Encrypt=True;TrustServerCertificate=True

# Azure SQL
Server=tcp:<server>.database.windows.net,1433;Initial Catalog=PortfolioDb;Authentication=Active Directory Default;Encrypt=True
```

---

## Database migrations

Run from the solution root.

```bash
# Install the tool once
dotnet tool install --global dotnet-ef

# Apply all migrations
dotnet ef database update --project Portfolio

# Add a migration after changing entities
dotnet ef migrations add <Name> --project Portfolio --output-dir Data/Migrations

# Inspect and roll back
dotnet ef migrations list --project Portfolio
dotnet ef database update <PreviousMigrationName> --project Portfolio
dotnet ef migrations remove --project Portfolio

# Produce an idempotent script for a production DBA
dotnet ef migrations script --idempotent --project Portfolio --output migrate.sql
```

Migrations live in `Portfolio/Data/Migrations`. The initial migration creates the Identity tables
plus `Profiles`, `SiteSettings`, `SkillCategories`, `Skills`, `Experiences`, `Educations`,
`Projects`, `Certifications`, `SocialLinks` and `ContactMessages`.

---

## Seeded data and first login

`DbSeeder` ensures the admin role, account and site settings on startup. Demo data is inserted only
when creating the initial profile, so intentionally emptied sections are not repopulated:

1. The `Admin` role.
2. The owner account from the `AdminUser` configuration section.
3. The singleton `Profile` and `SiteSetting` rows.
4. Demo skills, experience, education, projects, certifications and social links, so the public
   site is never blank on a fresh database.

Sign in at `/account/login`:

| Field | Default |
| --- | --- |
| Email | `admin@portfolio.local` |
| Password | The value you configured through user secrets or `AdminUser__Password` |

> Existing accounts keep their passwords when configuration changes. If you used the old default
> password, change it immediately at `/account/change-password`. Rotate any SQL credentials that
> were previously committed, and configure the replacement connection string in the deployment environment.

---

## Routes

**Public**

```
GET  /                       Home
GET  /about                  About
GET  /skills                 Skills
GET  /experience             Experience
GET  /projects               Projects (paged, searchable)
GET  /projects/{slug}        Project detail
GET  /contact                Contact form
POST /contact                Submit a message
GET  /privacy                Privacy
GET  /resume/download        Resume PDF (attachment)
GET  /resume/preview         Resume PDF (inline)
GET  /error/{statusCode}     Friendly error page
```

**Account**

```
GET|POST /account/login
POST     /account/logout
GET|POST /account/change-password
GET      /account/access-denied
```

**Admin** — all require the `AdminOnly` policy

```
/admin/dashboard
/admin/profile
/admin/skills            /admin/skills/create            /admin/skills/edit/{id}            /admin/skills/delete/{id}
/admin/skillcategories   /admin/skillcategories/create   /admin/skillcategories/edit/{id}   /admin/skillcategories/delete/{id}
/admin/experiences       /admin/experiences/create       /admin/experiences/edit/{id}       /admin/experiences/delete/{id}
/admin/education         /admin/education/create         /admin/education/edit/{id}         /admin/education/delete/{id}
/admin/projects          /admin/projects/create          /admin/projects/edit/{id}          /admin/projects/delete/{id}
/admin/certifications    /admin/certifications/create    /admin/certifications/edit/{id}    /admin/certifications/delete/{id}
/admin/sociallinks       /admin/sociallinks/create       /admin/sociallinks/edit/{id}       /admin/sociallinks/delete/{id}
/admin/messages          /admin/messages/details/{id}    /admin/messages/delete/{id}
/admin/settings
```

All URLs are lower-cased by convention (`LowercaseUrls = true`).

---

## Resume generation

`ResumeService` serves the resume in two ways:

- **Uploaded file** — if the owner has uploaded a resume on the admin Profile screen,
  `/resume/download` serves that file as-is.
- **Generated PDF** — otherwise, QuestPDF renders `Documents/ResumeDocument.cs` from live database
  content: profile header and contact details, professional summary, experience, education,
  skills grouped by category, projects and certifications.

`/resume/preview` always renders the generated PDF, so the layout can be checked without
downloading. Both routes return `404` for anonymous visitors when **Settings → Enable resume download**
is turned off. Administrators can still download or preview through the Profile screen. Direct static-file
links to uploaded resumes are blocked.

QuestPDF is used under its Community licence, set in `Program.cs`. Review
<https://www.questpdf.com/license.html> to confirm you qualify.

---

## Logging

Serilog is configured entirely from `appsettings.json`:

- **Console** — human-readable, for development and container logs.
- **Rolling file** — `Logs/portfolio-<date>.log`, daily rollover, 10 MB cap per file, 30 files
  retained, enriched with machine name.

A bootstrap logger is installed before configuration is read, so a bad connection string or a
malformed settings file still produces a diagnosable message rather than a silent exit. Request
logging is enabled through `UseSerilogRequestLogging`, and EF Core command logging is raised to
`Information` in Development only.

Exclude `Logs/` from source control and make sure the application-pool identity can write to it.

---

## Security

- **ASP.NET Core Identity** with PBKDF2 password hashing.
- **Password policy** — minimum 8 characters requiring upper, lower, digit and symbol.
- **Lockout** — 5 failed attempts locks the account for 15 minutes.
- **Authorization** — `AdminControllerBase` carries `[Authorize(Policy = AdminOnly)]`, so a new
  admin controller is protected the moment it is created rather than when someone remembers the
  attribute.
- **Antiforgery** — `AutoValidateAntiforgeryTokenAttribute` is registered globally, so every
  non-GET request is validated whether or not the action opts in.
- **Upload validation** — server-side checks on extension, size (3 MB images / 8 MB documents)
  and signature checks, including WEBP and DOCX container structure; active SVG uploads are rejected.
  Signature validation is not a substitute for full content scanning.
  Stored names are GUIDs, never the client-supplied name, and the destination folder comes from an
  allow-list rather than the request. Path resolution is contained inside `wwwroot/uploads` to
  block traversal. Files belonging to resumes are only served by the resume controller.
- **Contact form** — required-field validation, email format, length limits, and an invisible
  honeypot field; submissions that fill it are logged and discarded while showing the normal
  success message.
- **Cookies** — `HttpOnly`, `SameSite=Lax`, secure when the request is HTTPS, 8-hour sliding
  expiry.
- **Transport** — HTTPS redirection and HSTS outside Development.
- **Output encoding** — Razor encodes by default, so user-entered content cannot inject script.

Before going live: change the seeded password, move the connection string out of
`appsettings.json`, and serve the site over HTTPS only.

---

## Deployment

### Publish

```bash
dotnet publish Portfolio/Portfolio.csproj -c Release -o ./publish
```

### Deploy to IIS

1. Install the [.NET 9 Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/9.0) on the
   server, then `net stop was /y && net start w3svc` (or restart IIS).
2. Copy `./publish` to, for example, `C:\inetpub\wwwroot\portfolio`.
3. Create an application pool:
   - .NET CLR version: **No Managed Code**
   - Pipeline: Integrated
   - Identity: `ApplicationPoolIdentity` (or a domain account for Windows-auth SQL)
4. Create the site or application pointing at the publish folder and bind it to your host name
   with an HTTPS certificate.
5. Grant the pool identity **Modify** on `wwwroot\uploads` and `Logs`, and **Read** elsewhere:

   ```powershell
   icacls "C:\inetpub\wwwroot\portfolio\wwwroot\uploads" /grant "IIS AppPool\PortfolioPool:(OI)(CI)M"
   icacls "C:\inetpub\wwwroot\portfolio\Logs"            /grant "IIS AppPool\PortfolioPool:(OI)(CI)M"
   ```

6. Set configuration. Prefer environment variables over editing `appsettings.json`:

   ```xml
   <!-- web.config -->
   <aspNetCore processPath="dotnet" arguments=".\Portfolio.dll" stdoutLogEnabled="false" hostingModel="inprocess">
     <environmentVariables>
       <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
       <environmentVariable name="ConnectionStrings__DefaultConnection" value="Server=.;Database=PortfolioDb;Trusted_Connection=True;TrustServerCertificate=True" />
       <environmentVariable name="AdminUser__Password" value="<a-strong-password>" />
     </environmentVariables>
   </aspNetCore>
   ```

7. If the pool runs as `ApplicationPoolIdentity` with Windows authentication to SQL Server, create
   a login for `IIS APPPOOL\PortfolioPool` and grant it access to `PortfolioDb`.
8. Browse the site. Migrations apply automatically at start-up; check `Logs\` if it does not come
   up.

### Deploy to Azure App Service

```bash
# One-time infrastructure
az group create --name rg-portfolio --location eastus
az appservice plan create --name plan-portfolio --resource-group rg-portfolio --sku B1
az webapp create --name <app-name> --resource-group rg-portfolio --plan plan-portfolio --runtime "DOTNETCORE:9.0"

# Azure SQL
az sql server create --name <sql-server> --resource-group rg-portfolio --location eastus \
  --admin-user sqladmin --admin-password '<a-strong-password>'
az sql db create --name PortfolioDb --server <sql-server> --resource-group rg-portfolio \
  --service-objective S0
az sql server firewall-rule create --name AllowAzure --server <sql-server> \
  --resource-group rg-portfolio --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0

# Configuration
az webapp config connection-string set --name <app-name> --resource-group rg-portfolio \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="Server=tcp:<sql-server>.database.windows.net,1433;Initial Catalog=PortfolioDb;User ID=sqladmin;Password=<a-strong-password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30"

az webapp config appsettings set --name <app-name> --resource-group rg-portfolio \
  --settings ASPNETCORE_ENVIRONMENT=Production AdminUser__Password='<a-strong-password>'

# Deploy
dotnet publish Portfolio/Portfolio.csproj -c Release -o ./publish
cd publish && zip -r ../app.zip . && cd ..
az webapp deploy --name <app-name> --resource-group rg-portfolio --src-path app.zip --type zip
```

Notes:

- Turn on **HTTPS Only** and set the minimum TLS version to 1.2.
- App Service's file system is not durable across restarts and scale-out. For anything beyond a
  single instance, move `wwwroot/uploads` to Azure Blob Storage or mount Azure Files.
- Prefer **Managed Identity** over a SQL password:
  `Server=tcp:<sql-server>.database.windows.net,1433;Initial Catalog=PortfolioDb;Authentication=Active Directory Default;Encrypt=True`.
- Send Serilog to Application Insights or the App Service log stream rather than local files.
- `EnableRetryOnFailure` is already configured, which matters for Azure SQL's transient faults.

### Deploy with Docker

A `Dockerfile` is included.

```bash
docker build -t portfolio:latest -f Portfolio/Dockerfile .

docker run -d -p 8080:8080 --name portfolio \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal;Database=PortfolioDb;User Id=sa;Password=<password>;TrustServerCertificate=True" \
  -e AdminUser__Password="<a-strong-password>" \
  -v portfolio-uploads:/app/wwwroot/uploads \
  portfolio:latest
```

Mount a volume at `/app/wwwroot/uploads` so uploaded images and resumes survive container replacement.

### SQL Server setup

```sql
CREATE DATABASE PortfolioDb;
GO

-- A least-privilege application login, rather than using sa
CREATE LOGIN portfolio_app WITH PASSWORD = '<a-strong-password>';
GO

USE PortfolioDb;
GO
CREATE USER portfolio_app FOR LOGIN portfolio_app;
ALTER ROLE db_datareader ADD MEMBER portfolio_app;
ALTER ROLE db_datawriter ADD MEMBER portfolio_app;
-- Needed only while migrations are applied at start-up:
ALTER ROLE db_ddladmin  ADD MEMBER portfolio_app;
GO
```

If you would rather not grant DDL rights to the application, generate a script and have it applied
separately, then drop `db_ddladmin`:

```bash
dotnet ef migrations script --idempotent --project Portfolio --output migrate.sql
```

Back up `PortfolioDb` on a schedule — it holds all site content, not just user accounts.

---

## Project structure

```
Portfolio.sln
└── Portfolio/
    ├── Areas/Admin/
    │   ├── Controllers/            Admin CRUD controllers + AdminControllerBase
    │   └── Views/                  Admin Razor views, layout, shared partials
    ├── Controllers/                Home, Projects, Resume, Account, Error
    ├── Data/
    │   ├── ApplicationDbContext.cs
    │   ├── Configurations/         Fluent API entity configuration
    │   ├── Migrations/             EF Core migrations
    │   └── DbSeeder.cs
    ├── Documents/                  QuestPDF resume layout
    ├── DTOs/                       Read models for views and the PDF
    ├── Helpers/                    Slug, dates, paging, mapping, validation, DI
    ├── Models/
    │   ├── Entities/               EF entities
    │   └── Enums/
    ├── Repositories/               Generic repository, per-aggregate repos, unit of work
    ├── Services/                   Business logic
    ├── ViewModels/                 Account, Admin, Public
    ├── Views/                      Public Razor views and shared partials
    ├── wwwroot/
    │   ├── css/  js/  images/  lib/
    │   └── uploads/                Runtime uploads (writable)
    ├── appsettings.json
    ├── Dockerfile
    └── Program.cs
```

---

## Licence

Released for personal portfolio use. QuestPDF is used under its Community licence — review
<https://www.questpdf.com/license.html> for the terms that apply to you.

## Regression tests

Run the NUnit regression suite without a SQL Server instance:

```bash
dotnet test Portfolio.Tests/Portfolio.Tests.csproj --configuration Release
```

Pull requests run the same suite in GitHub Actions without deploying the application.
