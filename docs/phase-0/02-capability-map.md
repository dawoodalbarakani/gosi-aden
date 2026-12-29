# Capability Map — Single-Institution Configurable Product

This is the reusable full-scope product map. Each deployed instance serves one institution only. The modules are reusable; the institution selects and configures the modules it needs. Module boundaries and build order are product-level decisions, while institution-specific policies are configuration.

| Module ID | Responsibility | Primary consumers | Depends on |
|---|---|---|---|
| platform-governance | Singleton installation profile, users, roles, organization, branches, delegation, audit, settings, module catalogue and feature activation | All staff and modules | — |
| institution-configuration | Institution identity, jurisdiction, calendars, currencies, languages, numbering, rule packs, workflow policies, branding, templates, retention and integrations | Authorized institution administrators | platform-governance, legal-rules |
| module-management | Module manifests, dependency graph, compatibility, activation, suspension, upgrade and retirement | Platform administrators | platform-governance |
| party-registry | Individuals, employers, establishments, representatives, identity evidence, deduplication | All operational modules | platform-governance |
| insured-lifecycle | Insured numbers, employment links, insured periods, wage history, record corrections | Insurance operations, individuals | party-registry |
| coverage-management | Covered categories, scheme membership, enrollment, exclusions and coverage history | Insurance operations | party-registry, insured-lifecycle, legal-rules |
| contribution-operations | Employer declarations, monthly payroll submissions, assessments, invoices, arrears, adjustments | Employers, contribution officers | party-registry, insured-lifecycle, coverage-management, legal-rules |
| legal-rules | Versioned jurisdiction/institution rule packs, source provenance, effective dates, applicability, parameters, safe expressions, approvals and simulation | Legal, operations, benefits, finance | platform-governance, institution-configuration |
| collection-reconciliation | Receipts, payment references, settlement, bank reconciliation, refunds and allocation | Finance, employers | contribution-operations |
| claims-management | Claims intake, evidence, case progression and decision records | Individuals, benefits officers | party-registry, insured-lifecycle, case-document-workflow |
| claims-benefits | Pension/benefit eligibility, calculations, beneficiaries, approvals and payment decisions | Individuals, retirees, benefits officers | claims-management, insured-lifecycle, legal-rules |
| employer-compliance | Inspections, evidence, violations, objections, disputes and enforcement referrals | Inspectors, employers, legal | party-registry, contribution-operations, legal-rules |
| workflow-engine | Configurable state machines, assignments, approval matrices, delegations, SLA, escalation and transition history | All modules | platform-governance, identity-access |
| case-document-workflow | Service requests, case queues, correspondence, documents, signatures, certificates and workflow instances | All staff and external users | platform-governance, party-registry, workflow-engine |
| digital-individuals | Insured-person, retiree and beneficiary self-service | Individuals | party-registry, insured-lifecycle, claims-benefits, case-document-workflow |
| digital-employers | Employer registration, worker changes, declarations, invoices, payments and certificates | Employers and accountants | party-registry, contribution-operations, collection-reconciliation |
| public-mobile-channels | Public information, mobile experience, assisted access and notifications | Public and service users | digital-individuals, digital-employers |
| finance-treasury | General ledger, receivables/payables, cash, budgets, fund accounting and reporting | Finance and leadership | collection-reconciliation, claims-benefits |
| enterprise-services | HR, procurement, fixed assets, correspondence, archive and investment administration | Internal departments | platform-governance, case-document-workflow |
| integration-platform | API gateway, bank/payment adapters, government identity, messaging and data exchange | Approved external systems | platform-governance |
| analytics-reporting | Operational reports, actuarial extracts, audit reports and management dashboards | Leadership, auditors, authorized analysts | Approved data providers |

## Module and configuration boundaries

- Module activation is a product capability decision for this installation; it is not user authorization.
- Each module declares dependencies, permissions, APIs, events, migrations, configuration schema, background jobs, data ownership and retention behavior.
- Workflow definitions and legal rule packs are versioned configuration artefacts, not hardcoded per-country code.
- Organization units and branch scopes exist inside the one institution; they are not tenant boundaries.
- Module disablement preserves data and audit evidence; retirement is a controlled lifecycle.

## Proposed dependency order

1. platform-governance, identity-access and organization
2. module-management and institution-configuration
3. party-registry and legal-rules infrastructure
4. insured-lifecycle and coverage-management
5. contribution-operations and collection-reconciliation
6. claims-management and claims-benefits
7. workflow-engine, employer-compliance and case-document-workflow
8. digital-individuals and digital-employers
9. finance-treasury and enterprise-services
10. integration-platform and analytics-reporting

The ordering is a planning hypothesis, not a confirmed release plan. Legal-rules metadata, safe evaluation and workflow infrastructure may be implemented generically, but institution-specific rule activation and financial operations remain approval-gated.

## Cross-cutting capabilities

- Identity proofing, authentication, authorization, delegation and consent where applicable.
- Data lineage, audit trails, retention, legal holds and correction history.
- Arabic RTL / English LTR, localization, accessibility and assisted service.
- Notification delivery and delivery evidence.
- Idempotency, concurrency control, reconciliation and exception queues.
- Security monitoring, observability, backup, restore and disaster recovery.
- Configuration versioning, approval, simulation, diff and activation controls.
- Deterministic legal-rule evaluation with reproducible decision evidence.
- Declarative workflow execution with server-side authorization and separation of duties.
