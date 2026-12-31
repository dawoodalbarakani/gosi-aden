# Organizational Structure and Scope Model

**Status:** Implemented foundation and scoped registry vertical slices  
**Deployment invariant:** One institution per installation; the organization hierarchy is internal to that institution.

## Organizational model

Organizational unit types are configurable codes, not a fixed enum. An installation may define head offices, regions, branches, departments, funds, service centres or its own terminology. Each unit has a parent, effective dates, lifecycle status and optimistic version.

A closure table, organization_unit_closure, stores every ancestor/descendant relationship, including a self-row at depth zero. Creating a child copies the parent's ancestors and adds the child's self-row in the same SaveChanges transaction. Foreign keys prevent dangling hierarchy references. Codes are unique among siblings and root units.

The initial API supports scoped listing, detail and creation:
- GET /api/v1/organization-units — organization.units.read
- GET /api/v1/organization-units/{id} — organization.units.read
- POST /api/v1/organization-units — organization.units.manage

New units are active by default and require an active, in-scope parent when one is specified. Root units are reserved for installation provisioning. Re-parenting, suspension, retirement and destructive deletion are not exposed yet; they require controlled subtree validation, historical ownership migration and approval.

## Row-level scope enforcement

UserOrganizationScope claims are parsed as typed grants (scope type + organization-unit UUID). The query layer resolves a grant only when both its UUID and type code match a persisted organization unit. The closure table expands a valid grant to descendants.

The following aggregates now have an owning organization-unit reference:
- employer
- insured_person
- employment_relationship

List/detail reads apply server-side closure-table predicates. Employment reads additionally require the caller to have scope over the employment relationship and both linked master records. Create operations require an active unit whose effective range covers the registration date and whose ancestry includes one of the caller's valid typed grants. A client cannot self-assign an arbitrary branch. Missing grants, invalid scope-type/ID pairs, null legacy ownership and cross-branch records are denied by default.

The PostgreSQL integration test seeds two branches and verifies that one branch's caller cannot list or retrieve the other branch's employer/person records, cannot see its employment record or history, and cannot transition its lifecycle. It also verifies that the caller can continue to read and manage records in the authorized branch.

## Migrations and compatibility

- 202612310001_OrganizationStructure — organization_unit and organization_unit_closure.
- 202612310002_EmploymentOrganizationScope — nullable employment_relationship.organization_unit_id plus FK/index.
- 202612310003_RegistryOrganizationScope — nullable employer.organization_unit_id and insured_person.organization_unit_id plus FKs/indexes.

The owner columns are nullable to preserve existing rows during migration. Those rows are deliberately excluded from scoped reads and cannot be used in new scoped employment relationships. A separately authorized, audited remediation process must assign valid owners before those records are operationally visible. Do not bulk-assign legacy rows to a default branch.

## Remaining production gates

This implementation is a first enforceable data-scope boundary, not a complete privacy certification. Frontend OIDC session/token acquisition, identity provisioning UX, scope assignment administration, branch-aware exports/reports/background jobs, field-level access, audit-in-transaction for registry creation, retention/data-subject policy, DB-level audit immutability, monitoring and independent security review remain required. Synthetic data only until those gates are closed.
