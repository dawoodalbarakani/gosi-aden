# Identity Persistence and Migration Design

**Status:** Dedicated Identity persistence, initial migration, PostgreSQL migration test, runtime store registration, OIDC local-user resolution, scope authorization and audit append service are implemented on the feature branch. Administrative workflows and database-level audit immutability remain pending.  
**Scope:** One institution per independent installation; no shared multi-tenancy.

## 1. Context and schema

IdentityPlatformDbContext derives from IdentityDbContext<ApplicationUser, ApplicationRole, Guid>. It is separate from PlatformDbContext and uses __IdentityMigrationsHistory. Runtime registration is conditional in Development and mandatory outside Development.

## 2. Local account mapping

Use ASP.NET Identity external-login records rather than email matching. The external identity key is the exact issuer/subject pair from a validated OIDC token. LoginProvider is oidc:<sha256-of-exact-issuer> and ProviderKey is the subject. Account linking is not automatic.

A missing or disabled local account is transformed to an unauthenticated principal. A fail-closed resolver is registered when Development has no Identity database; external-only tokens do not become application users.

## 3. Authorization

The claims transformation removes all externally supplied permission, local_user_id and organization_scope claims, and ignores/removes any internal marker. It then resolves the local account and derives permissions from local role grants and scopes from explicit identity_user_scope rows.

Permission policies use Permission:<key>. Organization-scope policies use OrganizationScope:<scopeType>:<guid> and require a valid local_user_id plus exact scope claim. Scope claims are not a substitute for query-level row filtering in business modules.

## 4. Audit service

IIdentityAuditWriter appends IdentityAuditEvent rows. The event records actor, action, target, UTC occurrence time, correlation ID and an allow-listed JSON summary. Unknown summary keys are dropped; oversized values are rejected. The allow-list deliberately excludes passwords, token values, secrets and unapproved personal data.

IdentityPlatformDbContext rejects tracked update/delete operations on audit rows. This guard does not prevent raw SQL, ExecuteUpdate/ExecuteDelete, database-owner access or privileged DBA changes. Database permissions, triggers or external WORM storage are future production hardening.

Mutation services must use a shared transaction to persist the state change and audit event atomically. The writer is not a substitute for those services; no identity management API is exposed yet.

## 5. Outstanding controls

- Audited transactional services for account, role, permission grant, scope and external-login lifecycle.
- Operator-controlled identity linking and one-time administrator enrollment.
- Server-side query predicates/data filters for each scope-sensitive business aggregate.
- Database-level audit immutability and retention policy.
- PostgreSQL integration coverage for local identity resolution, permission joins, scope checks and audit persistence.
