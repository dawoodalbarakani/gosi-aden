# Phase 0 — Discovery & Foundation

**Status:** In progress  
**Scope:** Full enterprise social-insurance platform and digital channels  
**Hosting:** Hybrid direction; topology not yet approved  
**Repository:** Public, documentation-only until approvals are complete

## 1. Product objective

Establish a secure, auditable, bilingual digital platform to support the Aden institution's legally authorized social-insurance operations and self-service channels. The system must preserve insured persons' rights, provide traceable administrative decisions, and support controlled service delivery to individuals, employers, retirees, and beneficiaries.

The system is not a replacement for institutional policy-making. It must implement only rules that have been formally approved and mapped to authoritative legal instruments and effective dates.

## 2. Stakeholders to identify and interview

| Stakeholder group | Discovery focus |
|---|---|
| Board / executive leadership | Mandate, strategy, delegated authority, approval matrix |
| Legal affairs | Applicable laws, amendments, regulations, circulars, disputes |
| Insurance operations | Registration, insured histories, wage records, contributions |
| Pension and benefits | Claims, eligibility, calculation, beneficiaries, payment decisions |
| Finance and treasury | Receivables, collection, reconciliation, disbursements, accounting |
| Branch management | Branch roles, service boundaries, workload, continuity |
| Inspection and compliance | Employer inspection, violations, objections, evidence |
| IT and information security | Existing systems, hosting, identity, network, backups, DR |
| Records and archives | Paper/electronic files, retention, digitization, legal holds |
| Employers and accountants | Employer registration, monthly declarations, payment, certificates |
| Insured persons and beneficiaries | Identity verification, self-service, accessibility, support |
| Banks / payment providers | Supported rails, reconciliation, settlement, dispute handling |

No stakeholder has been interviewed as part of this repository's initial research. These are target interview groups, not confirmed institutional commitments.

## 3. In-scope capability domains

- Institutional organization, branches, users, roles, delegation, and audit.
- Employer and establishment registry, including branches and representatives.
- Insured-person master registry, identity matching, and insured-number lifecycle.
- Employment relationships, insured periods, wage history, and corrections.
- Employer monthly declarations, contribution assessments, invoices, receivables, arrears, and reconciliation.
- Pension and benefit claims, eligibility assessment, calculation evidence, approval, and payment instructions.
- Beneficiaries, dependants, survivors, and entitlement evidence.
- Employer inspection, compliance cases, objections, and disputes.
- Case management, workflow, correspondence, document management, and certificates.
- Individual and employer portals, public website, and mobile access.
- Notifications, integration APIs, reporting, analytics, and operational monitoring.
- Finance, treasury, budgeting, procurement, HR, assets, and investment-related capabilities where confirmed as part of the institution's operating model.

## 4. Explicit exclusions from Phase 0 execution

- No production business logic or benefit formula.
- No real personal, payroll, pension, banking, or employer data.
- No live integrations or payment transactions.
- No migration or alteration of legacy records.
- No production deployment or institutional network access.
- No legal interpretation represented as binding advice.
- No claim that public online information is a complete or authoritative statement of current practice.

## 5. Discovery workstreams and deliverables

| Workstream | Required evidence / output | Gate owner |
|---|---|---|
| Legal baseline | Certified laws, amendments, regulations, circulars, effective dates, legal opinion | Legal affairs |
| Operating model | Organization chart, branch map, delegated authority, RACI | Executive / operations |
| Process discovery | Current-state BPMN or equivalent maps, forms, exceptions, service levels | Process owners |
| Data discovery | Data inventory, source systems, ownership, quality, retention, migration profile | Data owners |
| Technical discovery | System inventory, interfaces, network, hosting, identity, backup/DR | IT |
| Security and privacy | Classification, threat model, access model, incident and privacy requirements | Security / legal |
| Finance and actuarial | Accounting model, funds separation, valuation, calculation controls | Finance / actuarial |
| User experience | Personas, journeys, language, accessibility, assisted-service needs | Service owners |
| Delivery readiness | Approved PRD, capability map, architecture decisions, phased plan | Steering committee |

## 6. Required discovery questions

1. Which exact legal entity and administrative mandate is the target system serving?
2. Which laws and amendments are currently applied by the Aden head office, and from which effective dates?
3. Which regulations, board decisions, ministerial decisions, circulars, court rulings, and transitional instructions modify daily practice?
4. Are there legacy systems, spreadsheets, registers, or parallel branch databases? Who owns each source?
5. What are the official insured-number, employer-number, and claim-number formats?
6. What is the authoritative identity evidence and duplicate-resolution procedure?
7. Which branch functions may be performed locally and which require central approval?
8. What are the official approval thresholds and separation-of-duties requirements?
9. Which payment providers and banks are authorized, and what settlement/reconciliation evidence is required?
10. What hosting, data residency, connectivity, and disaster-recovery constraints apply?
11. Which languages and assisted-service channels must be supported?
12. What are the first measurable service outcomes and acceptance targets?

## 7. Working assumptions — not approved facts

- ASP.NET Core Web API with PostgreSQL is the target technical direction.
- A modular monolith is preferred initially to minimize distributed-systems complexity while preserving module boundaries.
- Arabic RTL is the primary interface direction; English LTR is planned.
- Hybrid hosting is a deployment preference, not permission to move protected records to a public cloud.
- Existing records may be paper-based, digital, or mixed; actual condition and quality are unknown.
- The institution will nominate legal, operational, data, security, and finance owners for formal sign-off.

## 8. Definition of Phase 0 done

Phase 0 is complete only when:
- Legal affairs supplies and signs off on the applicable legal baseline and rule inventory.
- Process owners validate current-state workflows and exception paths.
- Data owners approve the data inventory, identifiers, classification, retention, and migration principles.
- IT/security approve the hosting boundary, threat model, identity model, backup, recovery, and integration controls.
- Finance/actuarial owners approve the financial control model and the process for validating calculations.
- The PRD, capability map, architecture decisions, risk register, UX direction, and phased delivery plan are reviewed.
- The institution authorizes the next phase in writing.
