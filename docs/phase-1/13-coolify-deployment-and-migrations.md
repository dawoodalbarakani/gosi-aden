# Coolify deployment and controlled migrations

## Container images

- `Dockerfile.api`: .NET 10 ASP.NET Core API, port 8080.
- `Dockerfile.web`: Next.js 16 standalone runtime, port 3000.
- `apps/web/next.config.ts` enables standalone output.
- `.dockerignore` excludes build artifacts, local environment files and dependency directories.

## Deployment topology

- Web application: `https://gcss.momken.com`.
- API application: `https://api.gcss.momken.com`.
- PostgreSQL remains private on the Coolify project network.
- The web application uses `PLATFORM_API_BASE_URL=https://api.gcss.momken.com` as its server-side API target.
- The API is configured to trust the public local issuer `https://gcss.momken.com`.

## Controlled migrations

Normal API startup never migrates the database. After the API image is built and configured with both connection strings, run the explicit one-off command inside the API image/container:

```sh
dotnet SocialInsurance.Platform.Api.dll --migrate
```

The command applies PlatformDbContext migrations followed by IdentityPlatformDbContext migrations and exits. It must be run as a controlled release operation before enabling public traffic. The normal application command remains:

```sh
dotnet SocialInsurance.Platform.Api.dll
```

Do not enable automatic migration on every application restart.

## Production environment

API:
- `ASPNETCORE_ENVIRONMENT=Production`
- `ASPNETCORE_HTTP_PORTS=8080`
- `ConnectionStrings__Platform`
- `ConnectionStrings__Identity`
- `Authentication__LocalIssuer=https://gcss.momken.com`
- `Authentication__Audience=gosi-api`
- `Authentication__SigningKey` (base64-encoded, at least 32 random bytes)
- Temporary `Bootstrap__Token` (remove immediately after the first administrator is created)

Web:
- `NODE_ENV=production`
- `PLATFORM_API_BASE_URL=https://api.gcss.momken.com`

The Coolify PostgreSQL resource is private; never publish port 5432 or commit connection strings, signing keys or bootstrap secrets.
