# Identity Persistence and Migration Design

**Status:** Dedicated Identity persistence model, initial migration, PostgreSQL integration test, runtime store registration and OIDC-to-local-user resolution are implemented on the feature branch. Audited administration, scoped resource enforcement and bootstrap enrollment remain pending.  
**Scope:** One institution per independent installation. This design does not introduce shared multi-tenancy.

## 1. Context and schema

Use a dedicated IdentityPlatformDbContext derived from IdentityDbContext<ApplicationUser, ApplicationRole, Guid>. Keep it separate from PlatformDbContext, with the dedicated __IdentityMigrationsHistory table. Runtime registration is conditional in Development and mandatory outside Development.

## 2. Local account mapping

Use ASP.NET Identity's external login table rather than email matching. An external identity is the exact issuer/subject pair from a validated OIDC token. The issuer is converted to a stable oidc:<sha256> provider namespace and the subject is the provider key. This fits the existing Identity login composite primary key while ensuring the same subject from different issuers maps to different local identities.

Do not auto-link on email. An operator-controlled provisioning/linking flow must associate a validated issuer/subject pair with a local user. Missing mapping and disabled accounts resolve to no local identity.

## 3. Authorization claims

The API remains a JWT Bearer resource server. A claims transformation removes inbound permission, local_user_id and organization_scope claims, then resolves the local user and derives:
- local_user_id from the mapped local account.
- permission from role membership joined to identity_role_permission.
- organization_scope from explicit identity_user_scope assignments.

The permission policy handler continues to require an exact permission match. There is no wildcard interpretation. Organization-scope claims are context only; application services and query filters must enforce scopes server-side.

## 4. Runtime configuration and readiness

- ConnectionStrings:Identity configures the separate Identity context and its migration history table.
- Outside Development, missing Identity connection configuration prevents API startup.
- The readiness check verifies the Identity database when its connection is configured.
- Identity stores and role services are registered through AddIdentityCore, AddRoles and AddEntityFrameworkStores.
- Password complexity and lockout options are explicitly configured.
- No Database.Migrate() call is performed by API startup; migration execution remains a deployment operation.

## 5. Outstanding controls

Audited account/role/grant/scope mutation services, append-only audit enforcement, strict event redaction, operator-controlled external-login linking, one-time administrator bootstrap and server-side scope enforcement remain mandatory before user-management or protected business endpoints are exposed.
