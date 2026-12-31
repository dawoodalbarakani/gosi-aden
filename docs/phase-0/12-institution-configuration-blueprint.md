# Institution Configuration Blueprint

**Status:** Proposed product specification  
**Deployment invariant:** One institution per independent installation  
**Scope:** Reusable across countries and social-insurance schemes; no multi-tenant runtime

## 1. Purpose

Define how an installation is configured for one institution without country-specific code forks. The product ships with a neutral platform baseline. During provisioning, an authorized implementation team creates one institution profile, selects its jurisdiction and modules, configures organizational structures and operating policies, imports approved legal rule packs, validates the configuration, and activates the installation.

A second institution uses a separate deployment, database, object storage, secrets, identity boundary, backup policy, and release lifecycle. It does not become another tenant in this installation.

## 2. Non-negotiable invariants

1. Exactly one active institution profile exists per installation.
2. The institution may contain many branches, regions, departments, service centres, funds, offices and organizational units.
3. No tenant selector, tenant routing, or cross-institution data access is part of the runtime.
4. Institution-specific settings are data/configuration, not country-specific source-code branches.
5. Every consequential configuration change is versioned, attributable, reviewable and auditable.
6. Activated configuration is immutable as a historical version; changes create a new version.
7. Legal/financial rules cannot become active merely because an administrator saved them.
8. A module cannot be disabled while active dependencies or unresolved data-retention obligations exist.
9. Generic examples and automated tests use synthetic data only.
10. Secrets, private keys, credentials and integration tokens are never stored in ordinary configuration records or source control.

## 3. Configuration domains

| Domain | Configurable values | Guardrails |
|---|---|---|
| Institution identity | Official name, short name, legal form, emblem, contact channels, registration identifiers | One profile; sensitive identifiers access-controlled |
| Jurisdiction | Country, subnational area, legal jurisdiction, applicable scheme identifiers | Explicit jurisdiction and source provenance; no inferred law |
| Localization | Supported languages, default language, locale, time zone, date/number formats, direction | Per-user language preference cannot alter legal calculation context |
| Calendar | Gregorian or configured calendar display, working days, weekends, public holidays, fiscal year | Store canonical instants/dates consistently; legal date semantics explicit |
| Currency | Functional currency, permitted transaction currencies, minor-unit precision, rounding policy | Decimal arithmetic; currency code required on monetary records |
| Numbering | Insured, employer, claim, invoice, receipt, case and document sequences | Atomic allocation; no reuse; format versioning; concurrency-safe |
| Organization | Headquarters, branches, departments, funds, service centres, regions and reporting hierarchy | One institution; organizational scope is not a tenant boundary |
| Modules | Enabled modules, dependencies, feature capabilities, lifecycle state | Dependency graph validation and safe retirement |
| Legal policies | Coverage, contribution branches, wage bases, rates, caps, eligibility, benefit formulas, penalties | Legal provenance, effective dates, approvals and tests |
| Operations | Workflows, approval matrices, delegations, service targets, inspection schedules | Separation of duties and immutable decision history |
| Documents | Templates, required attachments, retention classes, signature requirements | Versioned templates; evidence and retention controls |
| Access | Roles, permissions, branch scopes, data scopes, delegated authority | Least privilege; no configuration-based privilege escalation |
| Integrations | Provider types, endpoint references, data mappings, schedules | Secrets in vault; allowlists, consent/legal basis and audit |
| Notifications | Channels, templates, language, retries, delivery policy | Avoid exposing sensitive data in message bodies |
| Branding | Logo, colors, typography, terminology, public portal identity | Presentation-only; must not change legal/business semantics |
| Reporting | Report catalogue, dimensions, access scope, export policies | Row-level authorization and disclosure controls |

## 4. Provisioning lifecycle

1. **Unprovisioned:** application is installed; no institution profile exists; only setup administration is available.
2. **Draft:** profile and configuration are being entered.
3. **Validation:** structural, dependency, localization, legal-source and security checks run.
4. **Review:** named owners review the configuration domains assigned to them.
5. **Approved:** required approvers sign the exact configuration version.
6. **Activated:** the version becomes effective for permitted operations.
7. **Suspended:** operational activation is paused without deleting historical records.
8. **Superseded:** a later approved version replaces it for a defined effective period.

The installation must not expose contribution assessment, benefit calculation, or financial posting actions while required legal and finance configuration is incomplete or unapproved.

## 5. Configuration versioning and precedence

Use explicit configuration packages with immutable versions and effective dates. A proposed logical precedence is:

1. Product/platform defaults (neutral, non-legal defaults only).
2. Installation-level technical settings.
3. Institution profile settings.
4. Module settings.
5. Approved policy/rule-pack settings.
6. User preferences (presentation only; never override policy).

No silent precedence is allowed for legal rules. If two approved rule sets overlap for the same subject, jurisdiction, scheme and effective date, validation must fail unless an explicit precedence/transition rule resolves the overlap.

Each configuration version records: identifier, version, status, created by/at, reviewed by/at, approved by/at, effective from/to, source references, change summary, validation report, test suite result and immutable content hash.

## 6. Conceptual singleton data model

- `Installation`: immutable installation identifier and deployment metadata; not a tenant.
- `InstitutionProfile`: exactly one active record per installation.
- `JurisdictionProfile`: country and optional subnational legal scope.
- `LocalizationProfile`: languages, locale, time zone and formatting.
- `CalendarProfile`: calendar and working-day rules.
- `CurrencyProfile`: functional and permitted currencies and rounding metadata.
- `OrganizationUnit`: hierarchical units inside the institution.
- `NumberingScheme`: typed sequence configuration and format versions.
- `ConfigurationPackage`: immutable versioned configuration snapshot.
- `ConfigurationSection`: typed section payload with schema version.
- `ConfigurationApproval`: reviewer, authority, decision, timestamp and evidence.
- `ConfigurationValidation`: rule/check identifier, outcome, diagnostics and run metadata.
- `ConfigurationChange`: before/after references, reason, actor and approval trail.

These are conceptual aggregates, not a final relational schema. Avoid a single untyped key/value table for all settings. Use typed, schema-versioned configuration sections with validation.

## 7. Administration experience

The Institution Setup area should provide:
- A guided setup wizard with resumable sections and completion status.
- A configuration dashboard showing draft, approved, active and blocked domains.
- A module manager with dependency explanations and migration impact.
- A legal rules workspace with source evidence, simulation and approval.
- A workflow designer with transition and authorization validation.
- A configuration diff viewer and rollback-by-new-version action.
- An exportable configuration package that excludes secrets and personal data.
- A readiness report showing blocked capabilities and missing approvals.

## 8. Change management

A change to an active setting must not rewrite historical records or silently recalculate prior periods. The change request identifies the intended effective date and affected records/processes. Where retroactive effect is legally approved, the system creates a controlled recalculation/adjustment batch with preview, authorization, idempotency and reconciliation; it never overwrites previously approved postings.

## 9. Acceptance criteria

- [ ] A clean installation can be provisioned for one institution without editing source code.
- [ ] A second institution can be provisioned through a separate deployment using a different configuration package.
- [ ] The application rejects a second institution profile in the same installation.
- [ ] Country, jurisdiction, locale, time zone, calendar, currency and numbering can be configured independently.
- [ ] Branches and departments can be created under the single institution.
- [ ] Configuration changes are versioned, diffable, approved and audited.
- [ ] Invalid or conflicting effective-dated policy configurations cannot be activated.
- [ ] Exports exclude secrets and protected personal data.
- [ ] Deactivation and rollback preserve history and do not delete operational records.
- [ ] Readiness checks block legal/financial actions until required approvals exist.
