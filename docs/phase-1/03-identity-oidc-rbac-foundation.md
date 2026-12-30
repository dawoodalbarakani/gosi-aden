# Identity, OIDC and RBAC Foundation

**Status:** JWT bearer validation, local identity resolution, exact permission grants, organization-scope authorization and an append-only audit writer are implemented on the feature branch. Identity administration, audited mutation orchestration, external-login linking and bootstrap enrollment remain pending.

## Deployment trust boundary

Each installation is one institution with its own identity configuration, users, database and secrets. The platform is an OIDC relying party / JWT resource server. It does not issue tokens.

## OIDC validation and local identity

- Authority and Audience are per-installation configuration. Production requires Authority, Audience and ConnectionStrings:Identity; missing configuration prevents startup.
- Authority must be an absolute URI and HTTPS outside Development.
- JWT Bearer validates token signature, issuer, audience and lifetime using provider metadata and signing keys.
- The exact validated iss + sub pair maps to an existing local user through ASP.NET Identity external-login records.
- LoginProvider is a stable SHA-256 namespace derived from the exact issuer string; subject is the provider key. Same subject from different issuers cannot collide.
- No email auto-linking. Account linking must be operator-controlled and audited.
- Missing mappings and disabled local accounts are converted to anonymous principals. A valid external token alone is insufficient to authenticate into the institution's application.
- Incoming permission, local_user_id, organization_scope and internal transformation-marker claims are removed before local values are derived. No caller-supplied marker can bypass resolution.
- Development without an Identity connection uses a deny-all resolver; protected endpoints do not accept external-only identities.
- JWT Bearer remains the API scheme. ASP.NET Identity provides local persistence and role stores, not cookie sign-in.

## Permission and scope authorization

- Permission claim: permission. Dynamic policy: Permission:<permission-key>.
- Permissions come only from local user-role membership joined to identity_role_permission; matching is exact and case-sensitive; no wildcard grants.
- Organization scope claim: organization_scope in scopeType:guid form.
- Dynamic scope policy: OrganizationScope:<scopeType>:<scope-guid>.
- Scope authorization requires both a local_user_id and an exact organization_scope claim. Missing or mismatched scopes are denied.
- Claims-based scope authorization is an endpoint-level gate. Business services and database queries must additionally constrain returned rows to the authorized scope; claims must never replace query predicates.

## Audit controls

- IIdentityAuditWriter appends identity audit events with actor, action, target, UTC timestamp and request correlation identifier.
- Change summaries use an explicit allow-list (displayName, isEnabled, roleName, permissionKey, scopeType, scopeId, externalIssuerHash, accountStatus); unknown keys and null values are omitted; values over 512 characters are rejected.
- Passwords, tokens, secrets, raw credentials and unapproved personal fields are not serialized.
- IdentityPlatformDbContext rejects EF-tracked update/delete operations against audit events.
- This is an application-boundary safeguard, not a database-level immutable ledger. Production database roles, triggers/WORM retention and privileged access controls are separate hardening work.
- The writer is infrastructure only. Account/role/grant/scope mutation services must append audit records in the same transaction before administrative APIs are enabled.

## Persistence and startup

- IdentityPlatformDbContext is separate from PlatformDbContext and uses __IdentityMigrationsHistory.
- Identity stores are registered with AddIdentityCore, AddRoles and AddEntityFrameworkStores.
- Password complexity and lockout options are explicit.
- No default administrator, default password or signing key is seeded.
- No automatic Database.Migrate() call occurs during API startup.

## Remaining security gates

- Operator-controlled external-login link/provisioning flow with issuer/subject uniqueness checks and audit.
- Transactional account/role/grant/scope mutation services.
- Server-side query filters/specifications for every branch/department-scoped business dataset.
- One-time administrator enrollment with deployment-provided secret, single-use semantics and audit.
- Database-level audit protection and retention policy.
- Do not expose user-management or sensitive business endpoints until these gates and PostgreSQL integration tests are complete.
