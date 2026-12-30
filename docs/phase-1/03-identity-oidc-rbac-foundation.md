# Identity, OIDC and RBAC Foundation

**Status:** First enforcement slice implemented; persistent identity administration and role-management workflows remain pending.

## Deployment trust boundary

Each installation is a single institution with its own identity configuration, user population, database and secrets. The platform is an OIDC relying party / JWT resource server. It does not issue tokens and must not accept unsigned, locally fabricated or implicitly trusted tokens.

## OIDC validation

- Authority (issuer/metadata endpoint) and Audience are per-installation deployment configuration, not source-code constants.
- `OidcAuthenticationConfiguration` validates the configuration before the API host starts.
- Production/staging environments require both values; a missing value prevents startup rather than silently leaving authentication unconfigured.
- Authority must be an absolute URI and must use HTTPS outside the Development environment.
- Development may omit both values so local health checks and integration tests can run without an external identity provider; partially configured or malformed values are still rejected.
- No issuer, audience, client secret or signing key is committed to the repository.
- JWT bearer validation must validate signature, issuer, audience and lifetime using provider metadata and signing keys.
- HTTPS metadata is required outside explicitly isolated local development.
- Missing or invalid authority configuration must fail closed; no development signing key or fallback issuer is permitted.
- The identity provider is responsible for MFA, credential lifecycle, recovery and interactive login. The platform validates access tokens on API requests.

## Permission model

- Authorization is permission-based, not role-name based at endpoint boundaries.
- Permission claim type: `permission`.
- API policy name: `Permission:<permission-key>`.
- Permissions should be stable namespaced keys, e.g. `institution.profile.read` and `institution.profile.update`.
- Roles are administrative bundles of permissions; role assignment and effective permissions must be auditable.
- Claims are trusted only after JWT validation. Client-supplied headers or request payloads must never grant permissions.
- Data scope (institution branch, department, service center) is a separate authorization dimension and must be enforced in application queries, not inferred from UI filtering.

## Persistence follow-up

The existing `PlatformDbContext` currently stores installation and institution setup records. ASP.NET Core Identity persistence must be introduced with explicit user, role, role-permission, user-role and audit entities, EF Core migration and PostgreSQL integration tests. Do not enable user-management endpoints until those tables and lifecycle controls exist.

## Operational safety

- Never log access tokens, refresh tokens, passwords or client secrets.
- Store provider client secrets in deployment secret storage, not appsettings committed to source control.
- Do not create a public self-registration endpoint.
- Bootstrap the first privileged administrator through a one-time, operator-controlled provisioning process with an audit event.
- Require segregation of duties for privileged role grants and sensitive permission changes.
