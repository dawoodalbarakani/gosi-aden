# Universal Social Insurance Management System

A configurable social insurance platform for one institution per independent installation. The product is designed to be adapted to different jurisdictions through approved configuration packages rather than hardcoded country-specific rules.

## Technology

- .NET 10 ASP.NET Core Web API
- PostgreSQL with EF Core 10
- Next.js 16, React 19 and TypeScript
- Arabic RTL and English LTR interface
- Native GOSI local identity using ASP.NET Core Identity, signed local access tokens and rotating refresh sessions

## Identity and sign-in

GOSI owns its local user accounts, password hashes, roles, permissions, organization scopes, lockout controls and audit events. Interactive sign-in does not depend on Momken Auth or another external identity provider. The API issues short-lived signed access tokens and rotates opaque refresh sessions through HttpOnly cookies. The first administrator is provisioned through a one-time deployment secret; no default username or password is shipped.

See [Native GOSI Identity and Authentication](docs/phase-1/12-native-gosi-identity-and-authentication.md) for the flow, endpoints and required deployment settings.

## API

- Health: `/health/live` and `/health/ready`
- OpenAPI: `/openapi/v1.json`
- Swagger UI: `/docs` when API documentation is enabled
- Local authentication: `/api/v1/auth/*`
- Employer registry: `/api/v1/employers`
- Insured-person registry: `/api/v1/insured`
- Employment and coverage: `/api/v1/employment`
- Organizational structure: `/api/v1/organization-units`

## Deployment security

Production requires separate platform and identity connection strings, a private PostgreSQL network path, a configured local token issuer/audience/signing key, HTTPS, and a temporary one-time bootstrap secret. Apply EF Core migrations through a controlled deployment operation; the API does not automatically migrate production databases on startup.

The current repository work is tracked in the open draft pull request. Synthetic data only; do not load real personal or employer data until security, privacy, operational and legal approval gates are complete.
