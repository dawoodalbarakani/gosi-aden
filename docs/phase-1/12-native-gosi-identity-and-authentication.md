# Native GOSI Identity and Authentication

## Decision

GOSI uses its own local identity boundary. The platform does not depend on Momken Auth or any external identity provider for interactive sign-in. Existing ASP.NET Core Identity persistence remains the source of truth for users, password hashes, roles, role permissions, organization scopes, lockout state and identity audit events.

The local issuer is configured as `Authentication__LocalIssuer` (production: `https://gcss.momken.com`). The local API audience is configured as `Authentication__Audience`.

## Authentication flow

- Passwords are verified by ASP.NET Core Identity's `UserManager`; password hashes are never handled by application code.
- New local accounts must be enabled and are subject to Identity lockout after five failed attempts.
- A local access JWT is signed with a deployment-supplied HMAC key of at least 256 bits and expires after ten minutes.
- Browser access and refresh tokens are HttpOnly, Secure in production, SameSite=Strict cookies. The access cookie is scoped to the application; the refresh cookie is scoped to the same-origin `/api/auth` proxy.
- Refresh secrets are random, stored only as SHA-256 hashes in ASP.NET Core Identity's existing user-token table, rotated on each refresh and protected by a serializable database transaction. The raw refresh token is never returned in JSON.
- The Next.js same-origin proxy forwards cookies to the API. Browser JavaScript does not read bearer or refresh tokens.
- Authentication endpoints are rate-limited by remote address. Identity lockout provides an additional account-level control.
- The existing local identity claims transformation resolves the issuer/subject pair to the local GOSI user and loads permissions and organization scopes from the identity database. Untrusted permission and scope claims are not accepted from the token.

## First administrator bootstrap

The first administrator is created once using `POST /api/v1/auth/bootstrap` with the `X-GOSI-Bootstrap-Token` header. The token is supplied only through the deployment secret `Bootstrap__Token`; it is never committed to the repository or logged. Bootstrap is disabled after a user exists or the append-only `auth.bootstrap.completed` audit event is present. The administrator is created with the existing strong password policy and the exact permission keys used by the current platform endpoints.

After bootstrap succeeds, remove `Bootstrap__Token` from the Coolify application environment and redeploy. Do not retain the bootstrap secret as a permanent credential.

## Required production settings

- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__Platform`: private PostgreSQL connection for platform data.
- `ConnectionStrings__Identity`: private PostgreSQL connection for identity data. It may use the same PostgreSQL database while retaining the separate identity migration history table.
- `Authentication__LocalIssuer=https://gcss.momken.com`
- `Authentication__Audience=gosi-api`
- `Authentication__SigningKey`: base64-encoded random key containing at least 32 bytes.
- `Bootstrap__Token`: temporary random one-time bootstrap secret; remove after first administrator creation.
- `PLATFORM_API_BASE_URL`: private HTTPS API base URL consumed by the Next.js server-side proxy.

## Endpoints

- `POST /api/v1/auth/bootstrap`: one-time first administrator setup.
- `POST /api/v1/auth/login`: username/email and password sign-in.
- `POST /api/v1/auth/refresh`: refresh-cookie rotation.
- `POST /api/v1/auth/logout`: revoke current refresh session and clear cookies.
- `GET /api/v1/auth/me`: current local principal, permissions and scopes.

## Operational gates

- Configure a secret manager and generate fresh production signing/bootstrap secrets.
- Apply existing Identity and Platform EF Core migrations before serving traffic. Automatic schema migration at API startup remains disabled.
- Complete the administrator organization-scope assignment and user/role/scope management UI before operational use.
- Add verified email delivery and password recovery before enabling self-service account recovery.
- Add a dedicated CSRF token strategy before introducing cross-site embedding or relaxing SameSite cookie policy.
- Add multi-device session listing/revocation and security notifications.
- Run independent security review, penetration testing, backup/restore testing and disaster-recovery exercises before production data is loaded.

This implementation is the native authentication foundation, not a claim that the full identity administration lifecycle is complete.
