# Employer Registry — Domain Design

## Intent
Establish the first operational business domain: a governed registry of employers and registered business entities for one independently deployed social-insurance institution. The registry becomes the authoritative employer master record used by later insured-person affiliations, contribution declarations, collection, compliance and service workflows.

## Goals
- Register and retrieve employers through versioned API endpoints.
- Support international and jurisdiction-specific identifiers without hardcoding one country's company-registration format.
- Preserve lifecycle state and auditable timestamps.
- Enforce employer-number and identifier uniqueness in PostgreSQL.
- Provide bounded, searchable, paginated read APIs.
- Protect every endpoint with explicit local permissions.
- Keep the frontend Arabic-first, RTL, responsive and consistent with the Premium Frontend UI direction.

## Non-goals for this milestone
- Multi-tenant or multi-institution operation.
- Employer self-service portal, external identity federation or public registration.
- Contribution rates, payroll declarations, payment capture or financial posting.
- Legal eligibility decisions or jurisdiction-specific identifier validation.
- Cross-branch sharing and delegated access workflows; registry ownership is assigned to one organization unit in this phase.
- Editing, suspension or closure workflows; these require approval and audit transitions.

## Domain model
### Employer
- Id: UUID.
- EmployerNumber: institution-issued unique business key; supplied by authorized staff in this milestone.
- LegalName: required, maximum 250 characters.
- TradingName: optional, maximum 250 characters.
- EntityTypeCode: configurable code, required.
- CountryCode: uppercase two-letter country code.
- JurisdictionCode: institution-defined jurisdiction code.
- Status: new registrations begin in pending_review; only approved workflows may activate, suspend or close an employer.
- RegisteredOn: optional jurisdictional date.
- CreatedAt, UpdatedAt: UTC instants.
- Version: optimistic concurrency counter reserved for subsequent update workflows.

### Employer identifier
An employer may have zero or more identifiers. Each identifier carries an issuing country, identifier type, value and primary flag. The issuing country and type are normalized to uppercase; the value is trimmed but not case-folded because some jurisdictions may define case-sensitive identifiers. A unique constraint prevents the same value for the same issuing country and type. At most one identifier may be primary for an employer.

## Approaches considered
1. Direct EF entities exposed by the API — rejected because it couples public contracts to persistence and invites mass assignment.
2. Separate employer database/context — rejected for this phase because the existing installation's PlatformDbContext already owns platform master data and the product is a single-installation modular monolith.
3. Application service + abstraction store + EF Core PostgreSQL adapter + explicit DTOs — selected. It preserves module boundaries, allows unit tests of domain validation and PostgreSQL integration tests for relational invariants.

## API
- GET /api/v1/employers?search=&page=1&pageSize=25 — requires employers.read.
- GET /api/v1/employers/{id} — requires employers.read.
- POST /api/v1/employers — requires employers.create.
- List page size is bounded to 100; ordering is stable by employer number and ID.
- Creation accepts a request DTO and returns 201 Created; validation returns 400; duplicate business keys or identifiers return 409.
- No public endpoint accepts or sets lifecycle status.

## Security and integrity
- Authentication must resolve to an enabled local Identity account.
- Permission checks are enforced on the API, never only in the UI.
- Read queries are no-tracking, bounded and filtered through the organization closure table using the caller's typed local scope grants.\n- Create requests must select an active, effective-dated organization unit inside the caller's scope; a client-supplied unit outside that scope is rejected.\n- Legacy rows with a null organization owner remain invisible and cannot be used in scoped employment registration until remediated.
- PostgreSQL constraints enforce uniqueness and primary-identifier invariants.
- Employer records are not physically deleted through this API.
- The registry stores master data only; it does not make financial or eligibility decisions.
- Audit integration is a follow-on dependency of the Identity Administration and domain audit milestone; creation events must be captured before production activation.

## Frontend experience
- Dedicated employer directory with summary, search, status filters and paginated table.
- Employer detail view presents identity, registration identifiers, jurisdiction and lifecycle status.
- Create form exposes only approved registry fields, including a required owning organization unit; status is system-controlled.
- Explicit unavailable/unauthenticated/empty/error states; synthetic preview records are visibly labelled and never submitted to the API.
- Keyboard navigation, visible focus, reduced motion and responsive layouts are mandatory.

## Acceptance criteria
- Invalid employer data is rejected before persistence.
- Duplicate employer number and duplicate scoped identifier are rejected by PostgreSQL.
- The API returns only bounded, stable pages.
- Anonymous and users without the required permission cannot read or create employer records.
- Creation always starts in pending_review.
- The API cannot accept a client-supplied status.
- No jurisdiction-specific registration-number pattern is embedded in the generic core.
- CI builds the API and web app and runs the test suite successfully.