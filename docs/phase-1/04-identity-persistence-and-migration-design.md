# Identity Persistence and Migration Design

**Status:** Identity persistence model and initial EF Core migration are checked in; PostgreSQL migration integration is verified in CI. Runtime Identity registration and authorization integration remain pending.  
**Scope:** One institution per independent installation. This design does not introduce shared multi-tenancy.

## 1. Current verified boundary

The current `PlatformDbContext` derives from `DbContext` and maps only the installation and institution-profile records. The API validates deployment-provided OIDC JWTs and enforces permission claims, but it does not issue credentials or persist users, roles, grants, or organizational scopes.

Do not describe the current platform as having persistent ASP.NET Core Identity.

## 2. Context and schema decision

Use a dedicated `IdentityPlatformDbContext` derived from:

```csharp
IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
```

Keep it separate from `PlatformDbContext` for this first identity slice. This isolates the Identity schema and avoids silently changing the existing platform snapshot. Both contexts use the same PostgreSQL database and installation, but have independent migration histories and explicit migration ownership.

The Identity context must use a dedicated migrations history table, for example `__IdentityMigrationsHistory`, and a dedicated migrations assembly or namespace. The exact choice must be encoded in infrastructure registration and verified by tests before rollout.

## 3. Identity entities

### ApplicationUser

- Primary key: `Guid`.
- Inherits ASP.NET Core Identity user.
- Normalized username and email remain governed by Identity's configured stores.
- Add optional display name and an enabled/disabled account state.
- Never store passwords, access tokens, refresh tokens, or external-provider secrets in custom profile columns.
- Disable account access through the supported sign-in/user validation path; do not delete a user referenced by audit history.

### ApplicationRole

- Primary key: `Guid`.
- Inherits ASP.NET Core Identity role.
- Stable normalized role name.
- Roles are installation-local. No tenant identifier is required because an installation has exactly one institution.

### Role permissions

Use an explicit join entity with a composite unique key `(RoleId, PermissionKey)`. Permission keys are stable, lowercase, namespaced identifiers (for example `contributions.read`). Store grants as data, not executable code. A role may have multiple permission grants; duplicate grants must be rejected by the database.

### Organizational scope

Represent authorization scope separately from permission grants. The first supported scope kinds are `institution`, `branch`, and `department`. A user may receive one or more explicit scope assignments. Scope resolution must validate that referenced organizational units belong to the active installation. Do not interpret a missing scope as unrestricted access.

## 4. Audit and privileged bootstrap

Audit account, role, permission-grant, and scope changes with actor ID, action, target type/ID, timestamp, correlation ID, and a structured before/after summary that excludes credentials and secrets.

The first administrator must be provisioned through an explicit, one-time deployment bootstrap operation. Do not seed a known password, create a default production account, or expose an unauthenticated public registration endpoint. Bootstrap must be disabled after successful completion and recorded in an auditable installation state.

## 5. OIDC and local identity responsibilities

Keep the existing JWT bearer resource-server mode. The OIDC provider authenticates the principal; the platform resolves the stable external subject to a local user and applies local account status, role grants, and organizational scopes.

Do not silently trust arbitrary permission claims supplied by an external token once local role administration is enabled. Define and test the authoritative permission-resolution path before enabling protected business endpoints. Preserve the existing exact-claim authorization foundation only as an interim boundary.

## 6. Migration implementation gate

The implementation must not hand-author or approximate the EF Core model snapshot. Generate the migration and snapshot using the repository's pinned .NET 10 SDK and EF Core 10.0.16 tooling against the actual compiled model.

Required sequence:

1. Add Identity EF Core package pinned to the same EF Core patch level.
2. Add user, role, role-permission, user-scope, and audit entities plus explicit constraints and indexes.
3. Add focused model tests first, including unique normalized names, unique role-permission grants, foreign keys, and restrictive deletion behavior.
4. Generate the dedicated Identity migration and snapshot with the pinned `dotnet ef` tooling; check both files into the feature branch and review the model diff.
5. Apply the checked-in migration to an ephemeral PostgreSQL instance in CI, not SQLite or EF's in-memory provider.
6. Verify migration up/down behavior where safe, uniqueness constraints, and a user-role-permission-scope round trip.
7. Verify the existing platform migration and its snapshot remain unchanged.
8. Add an API test proving an inactive local user cannot access a protected endpoint even with a cryptographically valid OIDC token.
9. Only then mark persistent Identity as implemented.

The checked-in migration includes the audit-event model and was compiled and applied by the PostgreSQL CI integration test. Keep runtime Identity disabled until the remaining local-user, account-state, permission and scope enforcement tests pass.

## 7. Security and operational invariants

- One independent installation maps to one institution; no tenant discriminator or cross-institution user switching.
- Use GUID keys and PostgreSQL-native constraints.
- Use least privilege and deny by default.
- Keep permission checks separate from data-scope checks; both must pass.
- Changes to roles, grants, scopes, and account status require authorization and audit.
- Do not hard-delete users, roles, grants, or audit records that are referenced by historical activity.
- Never log credentials, bearer tokens, password hashes, or provider secrets.
- No production bootstrap, account creation, or role mutation until migration and authorization integration tests pass.

## 8. Completion criteria

Persistent Identity is complete only when the dedicated context, generated migration and snapshot, PostgreSQL CI integration, local-user resolution, account-state enforcement, role-permission administration, organizational scopes, audit records, and one-time bootstrap are implemented and verified. Until then, the API remains an OIDC JWT resource server with claim-based permission enforcement only.

## 9. Initial model implementation progress

The following model foundation has now been added on the existing feature branch:

- `ApplicationUser : IdentityUser<Guid>` with display name, enabled state, creation timestamp, and explicit organizational-scope navigation.
- `ApplicationRole : IdentityRole<Guid>` with a description and permission-grant navigation.
- `RolePermissionGrant` with a composite primary key over role ID and permission key.
- `UserOrganizationScope` with a required scope identifier and unique user/type/scope assignment index.
- Dedicated `IdentityPlatformDbContext` with explicitly named Identity tables, PostgreSQL timestamp types, restrictive foreign keys, and the custom authorization tables.
- Focused model tests for GUID keys, unique normalized usernames, duplicate role-permission prevention, and duplicate scope prevention.

**Not yet wired into application startup:** the context is intentionally not registered with the runtime service collection and no Identity stores or user-management endpoints are exposed. The migration and snapshot are checked in, and PostgreSQL CI applies the schema and exercises synthetic user, role, permission, scope and audit-event persistence. Local-user resolution, enabled-account enforcement, audited bootstrap and runtime registration remain mandatory gates.


## 10. Audit event model progress

An initial audit-event persistence model has now been added to the Identity context:

- Nullable actor reference for system-originated events, with restrictive deletion behavior when an actor exists.
- Required action, target type, and target identifier.
- UTC event timestamp and optional correlation identifier.
- Structured change summary stored as PostgreSQL `jsonb`.
- Indexes for chronological queries, target history, and actor history.
- Model tests assert the JSONB mapping, query indexes, and restrictive actor relationship.

The checked-in `IdentityInitial` migration includes the audit-event table, its JSONB change summary, actor relationship and query indexes. CI compiles and applies this migration against PostgreSQL and verifies synthetic audit-event persistence. The audit entity remains a persistence model only; an audited write service, append-only enforcement, retention policy, and redaction/allow-list policy remain to be implemented before production use.
