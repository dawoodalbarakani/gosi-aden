# Domain and Data Discovery — No Production Schema Yet

**Status:** Conceptual inventory for interviews and source-system discovery. Not a database schema or approved data dictionary.

## 1. Candidate business aggregates and record families

| Domain | Candidate record families | Key questions before modeling |
|---|---|---|
| Organization | Legal entity, department, branch, office, service counter | Which organizational hierarchy and branch authority are official? |
| Party registry | Person, employer, establishment, representative, address, contact point | Which identifiers are authoritative? How are duplicates resolved? |
| Insured lifecycle | Insured number, employment episode, insured period, wage history, status history | How are concurrent jobs, breaks, transfers, and historical corrections represented? |
| Contributions | Monthly declaration, payroll line, assessment, invoice, arrears, adjustment | Which wage components are insurable? What are due dates and dispute rules? |
| Collections | Payment reference, receipt, bank statement line, allocation, refund, reconciliation | Which channels are authorized? What is the evidence of settlement? |
| Benefits | Claim, claim evidence, eligibility assessment, calculation, decision, beneficiary allocation | Which legal rules and review authorities apply to each benefit? |
| Compliance | Inspection, finding, evidence, violation, objection, dispute | What due-process steps and statutory timelines apply? |
| Case management | Service request, case, task, correspondence, decision, notification | Which case types have legal deadlines and escalation paths? |
| Documents | Document metadata, source, classification, retention, legal hold, access log | Which originals must be retained and what constitutes admissible evidence? |
| Finance | Account, journal, subledger, fund, settlement, budget | What is the approved chart of accounts and fund-separation model? |
| Identity and access | User, role, permission, delegation, authentication event, access review | Is there an institutional identity source or approved federation? |

## 2. Identifier discovery

Do not invent or generate official identifier formats. Obtain the existing rules for:
- Insured person number.
- Employer / establishment number.
- Branch and office code.
- Employment or insured-period reference.
- Contribution declaration and invoice number.
- Claim and benefit decision reference.
- Payment instruction, receipt, and reconciliation reference.
- Case, document, and correspondence references.

Determine uniqueness scope, check digits, legacy aliases, reissue rules, merge/split procedures, and whether identifiers contain personal data.

## 3. Data ownership and quality

For every source system, register:
- System owner and business steward.
- System of record versus shadow copy.
- Record population, period coverage, and branch coverage.
- Schema, code sets, formats, and document types.
- Completeness, validity, uniqueness, consistency, and timeliness.
- Provenance and last update.
- Legal basis, access classification, retention, and permitted use.
- Migration disposition: migrate, reconcile, archive, retain read-only, or exclude.

## 4. Historical data controls

- Preserve original source extracts and their provenance under controlled access.
- Record all transformation rules and reconciliation totals.
- Do not silently merge duplicate identities.
- Keep rejected, quarantined, and unresolved records traceable.
- Reconcile counts and monetary totals by source, branch, period, and record type.
- Require business-owner sign-off on sampling, exceptions, and migration acceptance.
- Rehearse migration with synthetic or de-identified data only until a formally approved secure environment and data-processing authorization exist.

## 5. Conceptual modeling guardrails

- Separate identity, insured status, employment, wage, contribution, claim, beneficiary, decision, and payment concepts.
- Preserve effective-dated history and provenance.
- Use explicit jurisdiction and legal-rule version references.
- Model corrections as traceable events or adjustment records.
- Enforce uniqueness, referential integrity, transactions, idempotency, and concurrency at the data boundary.
- Keep document binaries in approved object/document storage and metadata/access history in the relational platform, subject to records policy.
- Do not design final tables, migrations, or seed data before source discovery and legal applicability review.
