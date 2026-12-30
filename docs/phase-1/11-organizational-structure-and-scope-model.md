# Organizational Structure and Scope Model

**Status:** Foundation implementation  
**Deployment invariant:** One institution per installation; the organization hierarchy is internal to that institution.

## Design

Organizational unit types are configuration codes, not a fixed enum. An installation may define head offices, regions, branches, departments, funds, service centres or its own terminology. Each unit has a parent, effective dates, lifecycle status and optimistic version.

A closure table (organization_unit_closure) stores every ancestor/descendant relationship, including a self-row at depth zero. It supports indexed descendant expansion for authorization queries without assuming a fixed hierarchy depth. Creating a child copies the parent's ancestors and adds the child's self-row in the same database unit of work.

## API

- GET /api/v1/organization-units — organization.units.read
- GET /api/v1/organization-units/{id} — organization.units.read
- POST /api/v1/organization-units — organization.units.manage

New units are active by default and require an active parent when one is specified. Codes are unique within the same parent level. Re-parenting and destructive deletion are intentionally not supported in this first slice; they require controlled subtree validation and historical ownership migration.

## Security boundary

UserOrganizationScope continues to represent local grants. The scope identifier is intended to reference an organization-unit identifier, and the unit type code must match the grant's scope type. The closure table is the basis for inheriting access to descendant units.

**Important:** this hierarchy and API are not sufficient to complete data isolation. Business query predicates, write-time ownership validation, legacy null-owner handling, and PostgreSQL integration tests must be completed for each sensitive aggregate before its endpoints are enabled for operational data. No real personal or contribution data should be entered until those gates are met.
