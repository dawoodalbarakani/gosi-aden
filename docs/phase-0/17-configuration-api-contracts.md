# Configuration and Module Management API Contracts

**Status:** Proposed API contract baseline; OpenAPI review required  
**API style:** Versioned REST/JSON, ASP.NET Core  
**Authentication:** OIDC/OAuth2-compatible identity boundary; authorization enforced server-side  
**Scope:** One institution per installation

## 1. Contract principles

- API version prefix: `/api/v1`.
- JSON uses camelCase; timestamps use ISO 8601 with explicit offset/UTC.
- Resource IDs are opaque UUIDs.
- Mutations use command semantics and return the resulting resource/version.
- Use ETag/If-Match or explicit row-version tokens for optimistic concurrency.
- Return RFC 9457 Problem Details for errors, with stable application error codes.
- Every mutation requires authenticated actor, authorization, correlation ID and audit event.
- Never expose secrets in GET responses, diffs, logs or exports.
- Configuration and workflow changes are validated before activation.
- APIs must not provide tenant selection or cross-institution lookup.

## 2. Configuration validation — initial implementation

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/v1/configuration/validate` | Validate a typed package payload against its registered package/schema version and effective-date rules; does not persist or activate it |

The first registered schema is `institution` version `1.0`. It validates required institution name, country code, jurisdiction code, default language and time-zone fields. The validation service returns structured diagnostics and does not execute arbitrary expressions. Authentication and persisted package workflows remain pending.

## 3. Installation bootstrap

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/installation/status` | Read provisioning state and required setup steps |
| POST | `/api/v1/installation/bootstrap` | Initialize first institution profile and owner identity in an unprovisioned installation |
| GET | `/api/v1/institution` | Read the singleton institution profile |
| PUT | `/api/v1/institution/draft` | Save draft profile changes |
| POST | `/api/v1/institution/validate` | Run profile and configuration validation |
| POST | `/api/v1/institution/submit-for-approval` | Submit a configuration snapshot for review |
| POST | `/api/v1/institution/activate` | Activate an approved institution configuration version |
| GET | `/api/v1/institution/readiness` | Return blocked/ready capability matrix |

Bootstrap is available only while installation status is `unprovisioned`. It is idempotent by bootstrap request key and must enforce the singleton institution invariant transactionally. Re-bootstrap cannot replace an active institution.

## 4. Configuration packages

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/configuration/packages` | List packages by type/status |
| POST | `/api/v1/configuration/packages` | Create a draft package |
| GET | `/api/v1/configuration/packages/{packageId}` | Read package metadata and typed sections |
| PUT | `/api/v1/configuration/packages/{packageId}/sections/{sectionKey}` | Replace a draft section using schema validation |
| GET | `/api/v1/configuration/packages/{packageId}/diff/{otherVersion}` | Compare immutable versions |
| POST | `/api/v1/configuration/packages/{packageId}/validate` | Validate schema, references, overlaps and dependencies |
| POST | `/api/v1/configuration/packages/{packageId}/simulate` | Simulate against synthetic or authorized test fixtures |
| POST | `/api/v1/configuration/packages/{packageId}/submit` | Submit exact package hash for review |
| POST | `/api/v1/configuration/packages/{packageId}/approvals` | Record domain-specific approval/rejection |
| POST | `/api/v1/configuration/packages/{packageId}/schedule` | Schedule an approved version |
| POST | `/api/v1/configuration/packages/{packageId}/activate` | Activate an approved package |
| POST | `/api/v1/configuration/packages/{packageId}/supersede` | Supersede with an approved replacement |
| GET | `/api/v1/configuration/readiness` | Show required/missing/invalid configuration sections |

Draft section updates require If-Match and cannot target an active package. Approvals bind to the canonical content hash, not only the package ID.

## 5. Module catalogue and lifecycle

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/modules/catalogue` | List product-supplied modules and capabilities |
| GET | `/api/v1/modules/installed` | List modules installed in this instance |
| GET | `/api/v1/modules/{moduleId}` | Read manifest and compatibility details |
| POST | `/api/v1/modules/{moduleId}/plan-activation` | Resolve dependencies and produce dry-run impact |
| POST | `/api/v1/modules/{moduleId}/activate` | Activate after approval and migration readiness |
| POST | `/api/v1/modules/{moduleId}/suspend` | Pause new operations/jobs without deleting data |
| POST | `/api/v1/modules/{moduleId}/plan-retirement` | Report dependencies, open work, retention and export impact |
| POST | `/api/v1/modules/{moduleId}/retire` | Retire only after preconditions and approvals pass |
| GET | `/api/v1/modules/{moduleId}/health` | Read module health and compatibility status |

Activation and retirement are asynchronous-capable operations. Return an operation resource with status, diagnostics and correlation ID when work cannot complete in one request.

## 6. Legal instruments and rule packs

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/legal/instruments` | Search registered legal sources |
| POST | `/api/v1/legal/instruments` | Register instrument metadata and document reference |
| GET | `/api/v1/legal/rule-packs` | List rule packs by jurisdiction/scheme/version/status |
| POST | `/api/v1/legal/rule-packs` | Create a draft pack |
| GET | `/api/v1/legal/rule-packs/{packId}` | Read pack and rule definitions |
| PUT | `/api/v1/legal/rule-packs/{packId}/rules/{ruleId}` | Edit a draft rule definition |
| POST | `/api/v1/legal/rule-packs/{packId}/validate` | Validate sources, schema, dates and conflicts |
| POST | `/api/v1/legal/rule-packs/{packId}/simulate` | Run test vectors and impact analysis |
| POST | `/api/v1/legal/rule-packs/{packId}/approvals` | Record legal/finance/actuarial approval |
| POST | `/api/v1/legal/rule-packs/{packId}/activate` | Activate an approved immutable pack |
| POST | `/api/v1/legal/evaluations` | Evaluate a permitted rule using explicit context |
| GET | `/api/v1/legal/evaluations/{evaluationId}` | Retrieve decision trace and pinned versions |

Evaluation API responses distinguish `completed`, `needsReview` and `blocked`. They include selected rule IDs, source references, engine version, pack version, input hash, rounding trace and result. Sensitive input facts are minimized in logs.

## 7. Workflow definitions and instances

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/v1/workflows/definitions` | List definitions and versions |
| POST | `/api/v1/workflows/definitions` | Create a draft definition |
| PUT | `/api/v1/workflows/definitions/{id}` | Edit a draft definition |
| POST | `/api/v1/workflows/definitions/{id}/validate` | Validate graph, roles, guards and SLA rules |
| POST | `/api/v1/workflows/definitions/{id}/simulate` | Simulate with synthetic cases |
| POST | `/api/v1/workflows/definitions/{id}/approve` | Approve exact immutable definition hash |
| POST | `/api/v1/workflows/definitions/{id}/activate` | Activate a version |
| GET | `/api/v1/workflows/instances/{id}` | Read case workflow state and authorized history |
| POST | `/api/v1/workflows/instances/{id}/transitions` | Request a transition; server evaluates guards and authority |
| POST | `/api/v1/workflows/instances/{id}/tasks/{taskId}/claim` | Claim an eligible task |
| POST | `/api/v1/workflows/instances/{id}/tasks/{taskId}/complete` | Complete task with required evidence |
| POST | `/api/v1/workflows/instances/{id}/delegate` | Apply an authorized time-bounded delegation |

Clients cannot PATCH workflow state directly. Every transition is a command with an idempotency key and expected instance version.

## 8. Organization and localization configuration

| Method | Endpoint | Purpose |
|---|---|---|
| GET/POST | `/api/v1/organization/units` | List/create organization units |
| GET/PUT | `/api/v1/organization/units/{id}` | Read/update a unit with effective dates |
| GET/POST | `/api/v1/localization/profiles` | List/create localization profiles |
| GET/PUT | `/api/v1/localization/profiles/{id}` | Read/update draft profile |
| GET/POST | `/api/v1/calendars` | List/create calendar profiles |
| GET/POST | `/api/v1/currencies` | List/configure allowed currencies |
| GET/POST | `/api/v1/numbering-schemes` | List/configure numbering schemes |

## 9. Error model

Use RFC 9457 Problem Details with fields:
- `type`, `title`, `status`, `detail`, `instance`.
- `code`: stable application error code.
- `correlationId`: support trace.
- `errors`: field/path diagnostics where applicable.
- `currentVersion`: concurrency conflict detail where safe.

Examples of stable codes:
- `INSTALLATION_ALREADY_PROVISIONED`
- `INSTITUTION_PROFILE_ALREADY_EXISTS`
- `CONFIGURATION_SCHEMA_INVALID`
- `CONFIGURATION_APPROVAL_HASH_MISMATCH`
- `CONFIGURATION_EFFECTIVE_DATE_CONFLICT`
- `MODULE_DEPENDENCY_MISSING`
- `MODULE_RETIREMENT_BLOCKED`
- `RULE_PACK_NOT_APPROVED`
- `RULE_EVALUATION_AMBIGUOUS`
- `WORKFLOW_TRANSITION_NOT_AUTHORIZED`
- `WORKFLOW_VERSION_CONFLICT`

## 10. Security and audit requirements

- Separate permissions for draft, validate, simulate, approve, activate, suspend and retire.
- Enforce branch/data scope on every resource query and command.
- Require stronger authentication for legal-rule approval and financial-impacting activation according to institution policy.
- Record actor, role/authority, timestamp, reason, correlation ID and content hash for all sensitive commands.
- Rate-limit bootstrap, authentication and public endpoints.
- Never include personal data, wage values, tokens or secrets in routine telemetry.
- Protect exports with explicit authorization, purpose and audit record.

## 11. Acceptance criteria

- [ ] OpenAPI describes all endpoints, schemas, permissions, errors and concurrency behavior.
- [ ] Bootstrap enforces one institution profile per installation.
- [ ] Active packages cannot be edited through the API.
- [ ] Approvals are bound to immutable hashes.
- [ ] Module activation/retirement requires validated operation plans.
- [ ] Legal evaluation returns explainable, pinned results or a typed blocked response.
- [ ] Workflow state changes occur only through authorized commands.
- [ ] Idempotency and optimistic concurrency are mandatory for high-impact mutations.
- [ ] No endpoint accepts a tenant/institution selector for cross-institution routing.
