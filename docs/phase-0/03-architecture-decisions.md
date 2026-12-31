# Architecture Decisions — Initial Proposal

**Status:** Proposed; review required before implementation.

## ADR-001 — ASP.NET Core API and PostgreSQL

**Decision proposal:** Use ASP.NET Core Web API with C# and PostgreSQL as the primary application and relational data platform.

**Rationale:** A mature typed backend and transactional relational database fit the domain's complex relationships, financial controls, auditable state transitions and reporting needs.

**To validate:** Supported .NET LTS version at implementation time, hosting/runtime support, PostgreSQL version policy, backup/restore, high availability and institutional operations capability.

## ADR-002 — Modular monolith first

**Decision proposal:** Begin with a modular monolith with strict module boundaries and API-first contracts. Do not begin with independently deployed microservices.

**Rationale:** The domain requires strong cross-module consistency, while initial scale, team topology, deployment capability and integration boundaries are not yet measured. A modular monolith reduces operational complexity and preserves a path to extraction if evidence justifies it.

**Constraints:** No cross-module table writes; explicit module ownership; transactional boundaries; documented events and contracts; avoid shared unbounded domain models.

## ADR-003 — Hybrid hosting subject to data classification

**Decision proposal:** Use hybrid hosting only after classifying data and approving data residency, connectivity, encryption, backup, identity and operational ownership.

**Initial boundary hypothesis:** Protected insured-person, wage, claims, pension and payment records remain within an institution-approved controlled environment. Public informational content and non-sensitive edge services may be hosted separately only after a formal security assessment.

**Not approved:** Any transfer of personal or financial records to a public cloud, SaaS analytics service or third-party processor.

## ADR-004 — API-first web and mobile clients

**Decision proposal:** Provide versioned APIs for staff applications, employer/individual portals, mobile clients and approved integrations. Client applications must not bypass server-side authorization or business rules.

**Frontend direction:** React + TypeScript, with a component system selected and version-pinned after prototype validation. Arabic RTL is primary; English LTR is also planned.

## ADR-005 — Evidence-preserving records

**Decision proposal:** Treat insured histories, contribution assessments, approved claims, benefit decisions and financial postings as auditable records. Corrections should create traceable adjustments rather than destructive overwrites.

**To validate:** Record retention, legal hold, archival, digital signature, evidentiary requirements and authorized deletion rules.

## ADR-006 — Legal rules are versioned configuration, not constants

**Decision proposal:** Store approved legal rule versions and their provenance, effective dates, applicability, approvals and test evidence. No formula or rate becomes active until legal and relevant finance/actuarial owners approve it.

**Rationale:** Public sources conflict on the applicable Aden framework, and rules can change over time.

## ADR-007 — Financial precision and ledger controls

**Decision proposal:** Use exact decimal arithmetic for money, explicit currency and rounding policies, immutable posting references, idempotent payment processing, reconciliation and separation of duties. Consider separate funds/sub-ledgers where the legal and accounting model requires them.

**To validate:** Chart of accounts, fund structure, accounting basis, payment channels, reconciliation windows and accounting standards.

## ADR-008 — Public repository without an open-source license

The repository is intentionally public, but no license has been selected or granted. Public visibility alone does not grant reuse rights. No confidential information or real operational records belong here.

## ADR-009 — One institution per installation (single-tenant product)

**Status:** Accepted product direction.

**Decision:** Every deployed installation serves exactly one social-insurance institution. That institution may contain multiple branches, departments, service centres, funds and organizational units. The application is not a shared multi-tenant SaaS runtime and does not host unrelated institutions as tenants in one database.

**Rationale:** The product must be reusable by institutions in different countries while preserving operational, legal, security and data ownership boundaries. Reuse is achieved through configuration and independent deployment, not tenant multiplexing.

**Consequences:**
- No tenant_id-based isolation model is required for unrelated institutions.
- Institution identity is a singleton installation profile, not a tenant selector.
- Branches, departments, funds, employer establishments and service offices remain first-class organizational dimensions within that one institution.
- Each institution receives its own database, secrets, identity configuration, storage, backups and deployment lifecycle.
- Optional modules can be enabled/disabled through controlled feature configuration, with dependency validation and migration compatibility.
- Reusing the product for another institution means provisioning a separate installation and loading a different institution profile and rule packs.

## ADR-010 — Jurisdiction-neutral core with configurable institutional policy

**Status:** Accepted product direction.

**Decision:** Keep universal social-insurance concepts in the core domain; store country-, jurisdiction- and institution-specific rules as versioned configuration/rule packs with effective dates, provenance, approval and tests.

**Configuration domains include:**
- Institution profile, country, subnational jurisdiction, time zone, calendar, languages, locale, currency and number/date formats.
- Legal instruments, insurance branches, covered populations, contribution payers/rates/bases/caps, eligibility, benefit formulas, waiting periods, ceilings, rounding, retroactivity and transitional rules.
- Organization structure, branch boundaries, numbering schemes, role/approval matrices, workflow states, service targets and document templates.
- Enabled modules, optional features, integration endpoint references/providers, notification channels, branding, retention and reporting dimensions.

**Constraints:**
- No Yemen, Saudi, Egypt, GCC or other country's law is hardcoded as a global default.
- Rule packs are immutable once activated; changes create a new version with an effective date and approval evidence.
- Rule evaluation must be explainable and reproducible against the exact rule-pack version used.
- Formula/rule configuration is validated and sandbox-tested; arbitrary unsafe code execution is not permitted.
- Generic product implementation and tests use synthetic fixtures and neutral example rules.
- Live legal calculations and financial postings require institution-specific rule approval and controlled activation.

## ADR-011 — Configurable modules and capability activation

**Status:** Accepted product direction.

**Decision:** Provide a module catalogue with dependency-aware enablement. Each installation activates the modules required by its institution. Disabling a module must not silently delete its data; module retirement uses an explicit migration and retention policy.

**Initial module groups:** Core platform; insurance operations; benefits; compliance; service delivery; digital channels; enterprise services; integration and analytics.

**Implementation guidance:** Feature flags are controlled configuration, not a substitute for authorization. Every enabled module must declare dependencies, permissions, migrations, navigation entries, APIs, background jobs and data-retention behavior.

## ADR-012 — Typed, versioned institution configuration

**Status:** Proposed for review.

**Decision:** Represent institution configuration as typed, schema-versioned sections grouped into immutable configuration packages. Enforce exactly one active institution profile per installation. Avoid an untyped universal key/value store.

**Rationale:** Configuration affects legal applicability, money, access, workflow and record lifecycle. Typed schemas, validation and version snapshots provide traceability and prevent accidental semantic drift.

**Consequences:**
- Platform defaults are neutral and non-legal.
- Institution, module and policy configuration have explicit ownership and validation schemas.
- User preferences are presentation-only and cannot override legal or operational policy.
- Configuration changes create a new version with diff, validation report, approval evidence and effective date.
- Secrets are stored in a dedicated secret manager and referenced, never embedded in configuration exports.
- Configuration rollback creates a new approved version; historical versions remain immutable.

## ADR-013 — Declarative module manifests and controlled lifecycle

**Status:** Proposed for review.

**Decision:** Modules declare dependencies, capabilities, permissions, APIs, events, migrations, configuration schemas, jobs, data classification and retirement behavior in validated manifests.

**Consequences:** Dependency cycles, incompatible versions and missing prerequisites block activation. Disabling a module does not drop its data. Module activation requires a dry-run, migration/backup readiness and post-activation health checks.

## ADR-014 — Declarative workflow and approval engine

**Status:** Proposed for review.

**Decision:** Model institutional procedures as versioned declarative state machines with server-side authorization, branch scope, approval matrices, delegation, SLA calendars and immutable transition history.

**Constraints:** Workflow definitions cannot execute arbitrary scripts or SQL. Active definitions are immutable; changes create new versions. In-flight instances remain pinned unless an explicitly approved migration policy is applied. Notifications use an outbox and idempotent delivery.

## ADR-015 — Safe deterministic legal-rule evaluation

**Status:** Proposed for review.

**Decision:** Evaluate institution-approved rule packs through a typed, constrained expression model with explicit input facts, decimal semantics, effective-date resolution and explainable output.

**Constraints:** No arbitrary code, database, network, file or process access from rule expressions. Missing, ambiguous, expired or unapproved rules block the operation; the engine never falls back to guessed or foreign rules. Every result pins the rule-pack and engine versions.
