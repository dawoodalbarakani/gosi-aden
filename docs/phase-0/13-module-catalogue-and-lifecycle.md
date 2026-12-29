# Module Catalogue and Lifecycle Specification

**Status:** Proposed product specification  
**Deployment model:** One institution per installation  
**Architecture:** Modular monolith with explicit module contracts

## 1. Module design principles

- A module is a deployable product capability boundary, not a tenant or customer boundary.
- The institution selects capabilities during provisioning and may enable additional capabilities later through a controlled change.
- Every module declares its identifier, version, dependencies, provided capabilities, permissions, routes, APIs, background jobs, events, data ownership, migrations, configuration schema, health checks and retirement policy.
- Module activation is not authorization. Users still require explicit permissions and organizational data scope.
- Modules may be optional, but foundational platform capabilities cannot be disabled.
- Module retirement must preserve records, legal evidence, audit history and export obligations.
- Prefer modular-monolith boundaries; do not create a microservice for each module by default.

## 2. Module groups

| Group | Module | Core capabilities | Initial classification |
|---|---|---|---|
| Platform | platform-core | Installation, singleton institution profile, localization, configuration, audit, health | Mandatory |
| Platform | identity-access | Users, authentication, MFA, roles, permissions, delegation, sessions | Mandatory |
| Platform | organization | Headquarters, branches, departments, service centres, funds, organizational scope | Mandatory |
| Platform | module-management | Catalogue, dependency graph, activation, compatibility and retirement | Mandatory |
| Registry | party-registry | Individuals, employers, establishments, representatives, identity evidence, duplicate resolution | Core domain |
| Registry | insured-lifecycle | Insured number, employment links, insured periods, wage history and corrections | Core domain |
| Insurance | coverage-management | Covered categories, scheme membership, enrollment and exclusions | Configurable |
| Insurance | contribution-management | Declarations, wage bases, assessments, invoices, arrears, adjustments | Configurable |
| Insurance | collection-reconciliation | Receipts, allocation, settlement, bank reconciliation and refunds | Configurable |
| Benefits | claims-management | Claims, evidence, case progression and decisions | Configurable |
| Benefits | pension-benefits | Retirement, disability, survivors, lump sums, grants and other configured benefits | Configurable |
| Benefits | beneficiary-management | Dependants, survivor records, eligibility evidence and changes | Configurable |
| Compliance | employer-inspection | Inspection planning, visits, findings, evidence and follow-up | Configurable |
| Compliance | violations-disputes | Violations, objections, appeals, disputes and enforcement referrals | Configurable |
| Services | case-management | Requests, queues, correspondence, tasks, SLA and escalation | Configurable |
| Services | document-management | Templates, uploads, indexing, signatures, retention and archive | Configurable |
| Channels | individual-portal | Insured-person, retiree and beneficiary self-service | Configurable |
| Channels | employer-portal | Employer onboarding, worker changes, declarations, invoices and certificates | Configurable |
| Channels | mobile-services | Mobile clients and assisted service channels | Configurable |
| Channels | public-information | Public website, service catalogue, FAQs and announcements | Configurable |
| Enterprise | finance-ledger | General ledger, subledgers, journals and financial periods | Configurable |
| Enterprise | treasury-payments | Cash, disbursement, payment instructions and reconciliation | Configurable |
| Enterprise | human-resources | Staff, positions, leave and internal HR processes | Optional |
| Enterprise | procurement | Requisitions, tendering, purchase orders and contracts | Optional |
| Enterprise | asset-management | Fixed assets, custody, depreciation and disposal | Optional |
| Enterprise | investment-administration | Investment registers, mandates and performance records | Optional; scope approval required |
| Platform services | integration-hub | API management, adapters, webhooks and data exchange | Configurable |
| Platform services | notification-center | SMS, email, push, in-app and delivery evidence | Configurable |
| Platform services | reporting-analytics | Operational reports, dashboards, extracts and analytics | Configurable |
| Platform services | search-index | Cross-module search under authorization filters | Configurable |

The catalogue is a product capability inventory. It does not assert that every institution legally operates every scheme or enterprise function.

## 3. Dependency graph

Minimum dependencies (additional dependencies may be declared by a module manifest):

- platform-core → none
- identity-access → platform-core
- organization → platform-core
- module-management → platform-core
- party-registry → platform-core, identity-access, organization
- insured-lifecycle → party-registry
- coverage-management → party-registry, insured-lifecycle, legal-rules
- contribution-management → party-registry, insured-lifecycle, coverage-management, legal-rules
- collection-reconciliation → contribution-management
- claims-management → party-registry, insured-lifecycle, case-management
- pension-benefits → claims-management, insured-lifecycle, legal-rules, beneficiary-management
- employer-inspection → party-registry, case-management
- violations-disputes → employer-inspection, legal-rules, case-management
- individual-portal → identity-access, party-registry, insured-lifecycle, case-management
- employer-portal → identity-access, party-registry, contribution-management
- finance-ledger → platform-core; integrations with collection and benefit modules through contracts
- treasury-payments → finance-ledger
- integration-hub → platform-core
- reporting-analytics → authorized data contracts from enabled modules

The legal-rules capability is a platform service that can be implemented as a bounded module; it must be available before any dependent calculation module is activated.

## 4. Module manifest contract

Each module manifest must declare:

- `moduleId`, display name, description, owner and semantic version.
- Supported platform/API versions and compatibility range.
- Required and optional module dependencies with minimum versions.
- Capabilities provided and capabilities consumed.
- Permissions and data-scope requirements.
- Navigation routes, API endpoints and event contracts.
- Database schema ownership and ordered migration set.
- Background jobs, schedules, retry/idempotency policy and operational health checks.
- Configuration schema and validation rules.
- Data classification, retention, export and legal-hold behavior.
- Activation, suspension and retirement preconditions.

Manifests are declarative data validated against a versioned schema. They cannot contain executable scripts supplied by administrators.

## 5. Lifecycle state machine

- **Available:** module exists in the product release but is not enabled.
- **Planned:** selected for a future activation window.
- **Installing:** prerequisites and migrations are being applied.
- **Enabled:** routes, jobs and capabilities are available subject to authorization.
- **Suspended:** operational entry points/jobs are paused; data remains readable to authorized administrators.
- **Retiring:** new operations are blocked while open cases, jobs, dependencies and retention obligations are resolved.
- **Retired:** no new operations; records remain retained/exportable under policy.
- **Upgrade-blocked:** compatibility or migration checks failed; current enabled version remains intact.

## 6. Activation transaction

1. Validate platform compatibility and module version.
2. Resolve the complete dependency graph and detect cycles.
3. Verify institution selection and required configuration sections.
4. Verify role/permission and data-classification declarations.
5. Check database backup/restore readiness and migration preconditions.
6. Generate a dry-run migration plan and impact report.
7. Require authorized approval for production activation.
8. Apply migrations in a controlled transaction or resumable migration unit.
9. Register routes/jobs/events only after successful migration.
10. Run module health and contract checks; record activation evidence.

A failed activation must leave the module unavailable and preserve the prior stable platform state. Never partially enable user-facing operations.

## 7. Safe disablement and retirement

Disabling a module:
- Stops new business operations and scheduled jobs according to a documented shutdown protocol.
- Does not drop tables or delete data.
- Preserves audit and legal evidence.
- Checks dependencies and refuses disablement if another enabled module requires it.
- Provides a read-only/export route when required by retention or legal obligations.
- Requires an explicit migration and retention decision before physical data removal; deletion is outside ordinary module toggling.

## 8. Feature flags versus module activation

Feature flags may control staged rollout, experiments and operational toggles within an enabled module. They must not:
- Grant permissions.
- Bypass approval workflows.
- Change legal rules.
- Hide records from audit.
- Substitute for module dependency validation.
- Be used to permanently remove a module's data.

## 9. Acceptance criteria

- [ ] The product exposes a typed module catalogue and dependency graph.
- [ ] A clean installation enables mandatory platform modules only.
- [ ] A module cannot be enabled when dependencies/configuration/compatibility checks fail.
- [ ] Dependency cycles are detected before activation.
- [ ] Module activation produces a reviewable dry-run and audit event.
- [ ] Module disablement is blocked when active dependants exist.
- [ ] Disablement preserves data and audit history.
- [ ] Every module has a manifest, owner, migration and retention declaration.
- [ ] Module selection never creates a second institution or tenant boundary.
