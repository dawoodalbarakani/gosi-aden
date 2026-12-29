# Capability Map

This is a proposed full-scope map for discovery. Module boundaries and build order require institutional validation before detailed specifications are written.

| Module ID | Responsibility | Primary consumers | Depends on |
|---|---|---|---|
| platform-governance | Organization, branches, users, roles, delegation, audit, configuration | All staff and modules | — |
| party-registry | Individuals, employers, establishments, representatives, identity evidence, deduplication | All operational modules | platform-governance |
| insured-lifecycle | Insured numbers, employment links, insured periods, wage history, record corrections | Insurance operations, individuals | party-registry |
| contribution-operations | Employer declarations, monthly payroll submissions, assessments, invoices, arrears, adjustments | Employers, contribution officers | party-registry, insured-lifecycle, legal-rules |
| legal-rules | Versioned legislation, effective dates, applicability, calculation parameters, approvals | Legal, operations, benefits, finance | platform-governance |
| collection-reconciliation | Receipts, payment references, settlement, bank reconciliation, refunds, allocation | Finance, employers | contribution-operations, legal-rules |
| claims-benefits | Claims, eligibility, pension/benefit calculations, beneficiaries, approvals, payment decisions | Individuals, retirees, benefits officers | insured-lifecycle, legal-rules, party-registry |
| employer-compliance | Inspections, evidence, violations, objections, disputes, enforcement referrals | Inspectors, employers, legal | party-registry, contribution-operations, legal-rules |
| case-document-workflow | Service requests, case queues, correspondence, documents, signatures, certificates, workflow | All staff and external users | platform-governance, party-registry |
| digital-individuals | Insured-person, retiree, and beneficiary self-service | Individuals | party-registry, insured-lifecycle, claims-benefits, case-document-workflow |
| digital-employers | Employer registration, worker changes, declarations, invoices, payments, certificates | Employers and accountants | party-registry, contribution-operations, collection-reconciliation |
| public-mobile-channels | Public information, mobile experience, assisted access, notifications | Public and service users | digital-individuals, digital-employers |
| finance-treasury | General ledger, receivables/payables, cash, budgets, fund accounting, reporting | Finance and leadership | collection-reconciliation, claims-benefits |
| enterprise-services | HR, procurement, fixed assets, correspondence, archive, investment administration | Internal departments | platform-governance, case-document-workflow |
| integration-platform | API gateway, bank/payment adapters, government identity, messaging, data exchange | Approved external systems | platform-governance |
| analytics-reporting | Operational reports, actuarial extracts, audit reports, management dashboards | Leadership, auditors, authorized analysts | All approved data providers |

## Proposed dependency order

1. platform-governance
2. party-registry and legal-rules (parallel discovery; implementation gated by legal approval)
3. insured-lifecycle
4. contribution-operations
5. collection-reconciliation
6. claims-benefits
7. employer-compliance and case-document-workflow
8. digital-individuals and digital-employers
9. finance-treasury and enterprise-services
10. integration-platform and analytics-reporting

The ordering is a planning hypothesis, not a confirmed release plan. Legal-rules must be established as governance and metadata before calculation logic can be activated.

## Cross-cutting capabilities

- Identity proofing, authentication, authorization, delegation, and consent where applicable.
- Data lineage, audit trails, retention, legal holds, and correction history.
- Arabic RTL / English LTR, localization, accessibility, and assisted service.
- Notification delivery and delivery evidence.
- Idempotency, concurrency control, reconciliation, and exception queues.
- Security monitoring, observability, backup, restore, and disaster recovery.
