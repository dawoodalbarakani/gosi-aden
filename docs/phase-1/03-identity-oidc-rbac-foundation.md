# Identity, OIDC and RBAC Foundation

**Status:** JWT bearer validation and local identity resolution are wired. Role-derived permission and organizational-scope claims are generated from the installation-local Identity database. Identity administration, audited mutation workflows and bootstrap enrollment remain pending.

## Deployment trust boundary

Each installation is a single institution with its own identity configuration, user population, database and secrets. The platform is an OIDC relying party / JWT resource server. It does not issue tokens and must not accept unsigned, locally fabricated or implicitly trusted tokens.

## OIDC validation

- Authority and Audience are per-installation deployment configuration, not source-code constants.
- OidcAuthenticationConfiguration validates configuration before the API host starts.
- Production/staging environments require Authority, Audience and ConnectionStrings:Identity; missing values prevent startup.
- Authority must be an absolute URI and must use HTTPS outside Development.
- Development may omit both OIDC values and the Identity connection string for local API/health tests. When Identity storage is configured, local identity resolution is enabled.
- No issuer, audience, client secret or signing key is committed to the repository.
- JWT bearer validation validates signature, issuer, audience and lifetime using provider metadata and signing keys.
- The identity provider is responsible for MFA, credential lifecycle, recovery and interactive login. The platform validates access tokens on API requests.

## Local account mapping

- The validated token's exact iss and sub pair is mapped to an existing local user through ASP.NET Identity's external-login mapping.
- LoginProvider is a stable SHA-256 namespace derived from the exact issuer string (oidc:<hex digest>); the subject remains the provider key. Identical subjects from different issuers therefore cannot collide.
- Account linking/provisioning must use a controlled administrative process. Email matching and automatic linking are prohibited.
- Missing mappings and disabled local users receive no local identity, permissions or organization scopes.
- A local_user_id claim is added only after successful local mapping.
- The API continues to use JWT Bearer; ASP.NET Core Identity is used for persistence, user/role stores and controlled account administration, not as a replacement cookie authentication scheme.

## Permission model

- Authorization is permission-based, not role-name based at endpoint boundaries.
- Permission claim type: permission.
- API policy name: Permission:<permission-key>.
- Permission keys are loaded from identity_role_permission through local user-role membership. Duplicate grants are collapsed; matching remains exact and case-sensitive.
- Any inbound permission, local_user_id or organization_scope claims are removed by the claims transformation before local values are added. An external OIDC token cannot grant local permissions by including a same-named claim.
- No wildcard permissions are implemented.
- Data scopes are emitted as organization_scope claims in scopeType:guid form. They are identity context only; business query filters and scoped authorization policies must still enforce them server-side before exposing scoped records.

## Persistence and startup

- IdentityPlatformDbContext is registered only when ConnectionStrings:Identity is present.
- The dedicated context uses __IdentityMigrationsHistory, separate from platform migration history.
- Production startup fails closed if the Identity connection string is missing.
- Identity password/lockout options are explicit and conservative. No default user, password or signing key is seeded.
- Migrations remain a deployment responsibility. The API does not call Database.Migrate() at startup.

## Remaining security gates

- Implement organization-scope authorization requirements and mandatory query-level enforcement for branch/department resources.
- Implement audited account/role/grant/scope mutation services with append-only event writes and strict change-summary allow-lists.
- Implement one-time, operator-controlled administrator enrollment; no public self-registration.
- Add administrative workflows for external-login linking with issuer/subject collision checks and audit.
- Do not enable user-management endpoints until audit and bootstrap gates are complete.
- Never log access tokens, refresh tokens, passwords, password hashes or provider secrets.
