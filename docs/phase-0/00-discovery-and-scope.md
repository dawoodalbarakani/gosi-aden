# Product Discovery — Universal Social Insurance Management System

**Status:** In progress  
**Scope:** Full reusable enterprise social-insurance platform and digital channels
**Deployment tenancy:** One institution per independent installation; no shared multi-tenant runtime  
**Hosting:** Hybrid direction; topology not yet approved  
**Repository:** Public; generic platform architecture and synthetic-data implementation may proceed, while institution-specific legal/financial operations remain approval-gated

## 1. Product objective

Establish a secure, auditable, configurable social-insurance management product that can be deployed independently for one institution in any country or jurisdiction. Each installation serves one institution, including its headquarters, branches, departments, employers, insured persons, retirees, and beneficiaries. The product must preserve insured persons' rights, provide traceable administrative decisions, and support controlled service delivery.

The product is not a replacement for institutional policy-making. It must separate universal domain capabilities from institution-configured policy. Each installation configures its own legislation, regulations, contribution schedules, eligibility, benefit formulas, workflow policies, and effective dates. Generic product development must not be blocked by missing legal documents for any one country; institution-specific rule activation remains controlled.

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

1. Which institution is this installation configured for, and what is its mandate, jurisdiction, and operating model?
2. Which laws, regulations, and approved internal policies should be loaded into this institution's rule pack?
3. Which legal instruments and institutional decisions modify each configured rule, and what are their effective dates and approval records?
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

## 8. Definition of product foundation done

Phase 0 is complete only when:
- The single-institution deployment model and jurisdiction-neutral product boundary are documented.
- Core modules, optional modules, dependencies, configuration surfaces, and extension points are defined.
- The institution setup wizard/profile model is defined.
- Legal rules are modeled as configurable, versioned, effective-dated rule packs; no one country's rules are embedded as global constants.
- Data ownership, identity, organization, access, security, and audit architecture are defined.
- Generic product workflows can be developed and tested with synthetic fixtures without waiting for one country's legal documents.
- Institution-specific legal rules and live financial operations remain activation-gated until the institution approves its configuration.
