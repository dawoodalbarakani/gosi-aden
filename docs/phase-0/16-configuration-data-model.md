# Configuration and Module Data Model

**Status:** Proposed logical data model; database review required  
**Target persistence:** PostgreSQL  
**Deployment invariant:** One institution profile per installation

## 1. Modeling principles

- Model institution identity as a singleton aggregate for the installation, never as a tenant collection.
- Keep operational organization units (branches, departments, funds, service centres) as child structures of the institution.
- Use typed relational tables for core identities, lifecycle, ownership and relationships.
- Use schema-versioned JSONB only for bounded configuration payloads whose schema is validated by the application; do not use an unrestricted EAV/key-value model.
- Store monetary values as `numeric(p,s)` with explicit currency; never use floating point.
- Use `timestamptz` for instants and `date` for legal/business dates where time-of-day is not meaningful.
- Use UUID primary keys for internal entities; institution-facing identifiers use separately governed numbering schemes.
- All mutable configuration has optimistic concurrency and audit history.
- Active configuration versions and approved rule/workflow packages are immutable.
- Database constraints enforce invariants that can be expressed relationally; application services enforce cross-aggregate validation.

## 2. Core installation and institution tables

### installation

| Column | Type | Notes |
|---|---|---|
| id | uuid PK | Stable installation identifier |
| product_version | text | Product release metadata |
| environment | text | deployment environment |
| created_at | timestamptz | Provisioning time |
| lifecycle_state | text | unprovisioned, active, suspended |

### institution_profile

| Column | Type | Notes |
|---|---|---|
| id | uuid PK | Singleton profile identity |
| installation_id | uuid FK UNIQUE | Exactly one profile per installation |
| official_name | text | Localized display via translation records |
| short_name | text nullable | Optional |
| country_code | char(2) | ISO 3166-1 alpha-2 where applicable |
| jurisdiction_code | text | Explicit institution-configured jurisdiction |
| legal_form | text nullable | Institution type |
| default_language | text | BCP 47 tag |
| time_zone | text | IANA time-zone identifier |
| profile_version | integer | Optimistic concurrency |
| status | text | draft, approved, active, suspended |
| created_at / updated_at | timestamptz | Audit metadata |

The database should enforce one row per installation using the unique `installation_id`. The installation bootstrap process refuses to create a second institution profile.

### institution_profile_translation

Localized names, descriptions and public-facing labels keyed by profile, language tag and field key. Translation values are presentation metadata, not legal identifiers.

### jurisdiction_profile

Stores explicit country and subnational legal scopes, scheme identifiers, validity periods and references to legal-source catalogues. It does not automatically infer applicable legislation from country code.

### localization_profile

Stores supported language tags, locale, direction, time zone, date/number formats and fallback language. User-level display preferences are separate.

### calendar_profile / calendar_day_rule

Stores calendar identifier, fiscal-year boundaries, working weekdays, holidays, weekend definitions and effective dates. SLA calendars and legal deadlines reference a pinned calendar version.

### currency_profile

Stores ISO currency code or explicitly governed non-ISO code, minor-unit scale, allowed operations and rounding policy. Monetary business records persist their own currency code and amount.

### numbering_scheme / numbering_counter

Stores document/record type, format template, sequence scope, reset policy, effective dates and concurrency-safe counter. Counter allocation uses an atomic database operation and never reuses issued numbers.

## 3. Organization model

### organization_unit

Fields: id, institution_profile_id, parent_id, unit_type, code, localized name reference, effective_from, effective_to, status, row_version.

Constraints:
- All units belong to the single institution profile.
- Parent relationships cannot create cycles.
- Unit codes are unique within the configured scope and effective period.
- A unit referenced by historical transactions cannot be physically deleted.
- Branch scope is an authorization dimension, not an institution/tenant boundary.

### organization_unit_closure (optional)

Use a closure table or materialized path only if hierarchy query requirements justify it. Keep parent_id as the authoritative relationship and validate cycles transactionally.

## 4. Configuration package model

### configuration_package

| Column | Type | Notes |
|---|---|---|
| id | uuid PK | Package identifier |
| package_type | text | institution, module, localization, operations |
| version | integer | Monotonic within package key |
| schema_version | text | Payload schema version |
| status | text | draft, validating, approved, scheduled, active, superseded, archived |
| effective_from / effective_to | timestamptz nullable | Explicit interval |
| content_hash | text | Hash of canonicalized package content |
| created_by / created_at | uuid, timestamptz | Actor and time |
| approved_by / approved_at | uuid, timestamptz nullable | Approval evidence |
| supersedes_id | uuid nullable | Prior package version |
| change_reason | text | Required for material changes |

### configuration_section

Fields: id, package_id, section_key, schema_version, payload_jsonb, payload_hash.

The application validates payload_jsonb against a versioned schema before save and activation. Sensitive credentials are excluded; secret references point to a dedicated secret manager.

### configuration_validation

Stores validation run, validator version, outcome, diagnostic code, severity, message, JSON path, execution time and report hash.

### configuration_approval

Stores package id/hash, approval domain, approver, authority reference, decision, reason, timestamp and evidence reference. Approval is invalid if the package hash changes.

### configuration_change_event

Append-only audit of create, edit, validate, approve, schedule, activate, suspend and supersede commands. Include actor, correlation ID, before/after hashes and reason.

## 5. Module model

### module_definition

Product-supplied catalogue metadata: module_id, version, compatibility range, manifest schema version, release status and manifest hash.

### module_dependency

Declares required/optional module ID, version range and capability dependency.

### installed_module

One row per module in the installation: module_id, installed_version, lifecycle_state, activated_at, suspended_at, configuration_package_id and row_version.

### module_activation_record

Stores requested change, dependency resolution snapshot, migration plan hash, backup readiness evidence, approver, outcome, health-check result and timestamps.

Do not let institution administrators modify product-supplied module manifests. Institution-level configuration may select modules and set declared configuration values only.

## 6. Rule-pack model

- `legal_instrument`: issuer, instrument type/number, title, publication date, effective date, source reference, certified status and document hash.
- `legal_rule_pack`: scheme, jurisdiction, version, status, engine compatibility, content hash and effective interval.
- `legal_rule`: stable rule ID, rule type, applicability scope, expression AST, priority, effective interval and source links.
- `legal_rule_source`: rule-to-instrument/article relationship and evidence notes.
- `legal_rule_test_case`: synthetic input snapshot, expected output and test classification.
- `legal_rule_evaluation`: pinned pack/engine versions, input hash, selected rules, trace, result and outcome.
- `legal_rule_approval`: legal/finance/actuarial approval domain, approver, authority and pack hash.

A rule-pack activation must validate effective-date overlap and applicability conflicts before changing the active pointer.

## 7. Workflow model

- `workflow_definition`: workflow key, module owner, version, schema version, status, effective interval and content hash.
- `workflow_state_definition`: states and terminal markers.
- `workflow_transition_definition`: from/to state, guard reference, command, required permissions and evidence requirements.
- `workflow_assignment_rule`: role, organization scope, queue and assignment strategy.
- `workflow_approval_rule`: approval sequence/quorum, maker-checker and delegation constraints.
- `workflow_instance`: business reference, pinned definition/version, current state, row version and timestamps.
- `workflow_task`: assignee, status, due date, SLA clock and task evidence.
- `workflow_transition_event`: append-only transition history, actor, authority, reason, correlation ID and event time.
- `workflow_instance_migration`: explicit in-flight migration plan, approvals, before/after versions and outcome.

## 8. Cross-cutting data controls

- Add `created_at`, `created_by`, `updated_at`, `updated_by` to mutable operational/configuration records where appropriate.
- Use append-only event/audit records for approvals, transitions, legal evaluations and financial postings.
- Use optimistic concurrency (`row_version` or ETag mapping) for concurrent edits.
- Use unique constraints for idempotency keys and external references.
- Index common effective-date, status, organization-unit and foreign-key access paths.
- Partition high-volume append-only event tables only after measured volume and retention requirements justify it.
- Use PostgreSQL row-level security only as defense in depth for branch/data scopes if appropriate; it is not a tenant-isolation layer.
- Apply retention and legal hold policy before physical deletion or archival movement.

## 9. Migration sequencing

1. Installation and singleton institution profile.
2. Identity, organization and audit.
3. Typed configuration packages, sections, validations and approvals.
4. Module catalogue, dependencies and installed-module state.
5. Legal instrument/rule-pack metadata and simulation records.
6. Workflow definitions, instances and append-only transition history.
7. Domain modules after their dependencies and contracts are reviewed.

Migrations must be additive where possible, backward-compatible across the deployment window, idempotently tracked, and tested against synthetic fixtures. Destructive schema changes require an explicit approved migration plan and recoverable backup.

## 10. Acceptance criteria

- [ ] A database constraint enforces at most one institution profile per installation.
- [ ] Organization units support multiple branches without tenant fields.
- [ ] Configuration payloads are typed/schema-versioned and validated.
- [ ] Active packages and approved hashes are immutable.
- [ ] Rule and workflow records pin exact versions.
- [ ] Money uses numeric precision and explicit currency.
- [ ] Audit/approval/transition evidence is append-only.
- [ ] Module activation and retirement have explicit state and migration records.
- [ ] Idempotency and optimistic concurrency are represented in the schema.
- [ ] Schema design is reviewed before EF Core migrations are generated.
