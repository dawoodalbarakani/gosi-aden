# Phase 0 Risk Register

| ID | Risk | Impact | Likelihood | Mitigation / evidence needed | Owner |
|---|---|---|---|---|---|
| R-01 | Conflicting public statements about the law applicable in Aden | Critical legal/benefit errors | High | Obtain certified law and amendments; signed legal applicability matrix | Legal affairs |
| R-02 | Missing complete text of 2008 amendment and executive regulations | Incorrect implementation | High | Obtain Gazette copies and consolidated legal opinion | Legal affairs |
| R-03 | Unknown data quality and duplicate insured identities | Rights and payment errors | High | Data profiling, identity policy, duplicate resolution and appeal process | Data owners |
| R-04 | Legacy records incomplete or inconsistent | Migration errors and service disruption | High | Source inventory, reconciliation, sampling, migration rehearsal | Operations / IT |
| R-05 | Public repository may expose confidential material | Privacy and security incident | Medium | Synthetic-only policy, review, secret scanning, contributor guidance | Project owner |
| R-06 | Hybrid hosting boundary not legally/security approved | Data exposure or service interruption | High | Classification, threat model, data residency and DR approval | IT / security |
| R-07 | Branch connectivity interruptions | Delayed services and duplicate operations | Medium | Offline process discovery, queued idempotent sync design, fallback procedures | IT / branches |
| R-08 | Financial postings and payment reconciliation not fully specified | Incorrect balances or disbursement | High | Approved accounting model, segregation, reconciliation and audit design | Finance |
| R-09 | Calculation engine cannot explain historical decisions | Legal challenge and loss of trust | High | Versioned rules, retained inputs, reproducible calculation evidence | Legal / actuarial |
| R-10 | Unclear delegated authority and approval limits | Unauthorized decisions | High | RACI, role matrix, approval matrix, separation-of-duties validation | Executive |
| R-11 | Unavailable or unstable external integrations | Failed services | Medium | Confirm providers, contracts, SLAs, sandbox and reconciliation evidence | IT / integration owners |
| R-12 | Scope too broad for a single release | Delivery delay and adoption failure | High | Modular capability map, phased releases, measurable MVP outcomes | Steering committee |

## Stop conditions

Stop progression to legal calculation implementation, live data migration, payment integrations, or production deployment if:
- Legal applicability is unresolved.
- Data classification and hosting boundary are unapproved.
- No accountable business owner exists for the affected process.
- Approval authority and audit requirements are undefined.
- Recovery and reconciliation procedures are untested.
