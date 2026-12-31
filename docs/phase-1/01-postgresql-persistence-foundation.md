# PostgreSQL Persistence Foundation

**Status:** Initial schema implementation; deployment and live database verification pending  
**Database:** PostgreSQL  
**ORM:** Entity Framework Core 10  
**Installation boundary:** One installation, one institution

## Implemented

- Added the Platform.Infrastructure project with EF Core and the Npgsql provider.
- Added a PostgreSQL PlatformDbContext with explicit snake_case table and column mappings.
- Added an installation table model with a fixed singleton key, a unique index and a check constraint restricting the key to 1.
- Added an institution_profile table model with a unique installation_id foreign key. This prevents a second profile from being attached to the same installation.
- Added an initial EF Core migration and model snapshot.
- Added a readiness health check that verifies the configured PostgreSQL connection can be reached.
- Kept liveness independent of database connectivity.

## Data type decisions

- Internal identifiers use PostgreSQL uuid.
- Instants use timestamptz / .NET DateTimeOffset.
- Free-form and governed codes use text; country and jurisdiction values are configured, not hard-coded to Yemen.
- Future monetary records must use numeric(p,s) and persist their currency code.

## Connection configuration

Set ConnectionStrings__Platform through the deployment secret/configuration system. Never commit credentials.

Example local-only environment variable:

    ConnectionStrings__Platform='Host=localhost;Port=5432;Database=social_insurance;Username=app;Password=secret'

The API starts without a connection string so developers can inspect liveness and OpenAPI locally, but /health/ready returns HTTP 503 until PostgreSQL is configured and reachable.

## Safety boundary

No migration is automatically applied at application startup. Apply reviewed migrations through the controlled deployment process after validating the target environment and backup/restore plan. No production database was contacted by this change.

## Remaining work

- Verify migration upgrade against a disposable PostgreSQL instance in CI.
- Add an installation provisioning service and repository.
- Add institution setup commands after authentication and authorization are established.
- Add audit, optimistic concurrency and configuration package persistence in subsequent slices.
