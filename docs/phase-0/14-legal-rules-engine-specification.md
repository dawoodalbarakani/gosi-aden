# Legal Rules Engine — Product Specification

**Status:** Proposed; domain and legal review required  
**Purpose:** Execute institution-approved rules reproducibly without embedding any country's legislation in application code.

## 1. Scope and boundaries

The engine evaluates structured, versioned policy and legal rules for one institution's configured jurisdiction and schemes. It supports eligibility decisions, coverage classification, contribution assessments, wage bases, benefit formulas, waiting periods, ceilings, penalties, rounding, deadlines and transitional provisions where the institution configures them.

The engine does not interpret unstructured legislation autonomously, determine which law applies, or approve its own rule packs. Qualified institutional owners translate authoritative instruments into structured rules, provide provenance, test them, and authorize activation.

## 2. Rule-pack structure

A rule pack contains:

- Pack identity, name, version, description and supported engine schema version.
- Institution installation identifier (internal scope only; no tenant routing).
- Country, subnational jurisdiction and scheme identifiers.
- Legal instrument references: issuer, instrument type/number, title, publication date, effective date, article/section, source URI or document reference, certified-copy status and reviewer notes.
- Rule definitions with stable IDs and semantic versions.
- Applicability predicates: covered population, scheme, event type, location, employment category and other explicitly modeled conditions.
- Effective period with inclusive start and exclusive end instants/dates as appropriate to the legal domain.
- Parameters, formula definitions, caps, floors, thresholds, rates, payer allocations, rounding and calendar semantics.
- Priority and conflict-resolution declarations.
- Transitional and grandfathering provisions.
- Test vectors, expected outcomes and boundary cases.
- Legal review, finance/actuarial review and approval records.
- Content hash and activation evidence.

A legal instrument can support multiple rules; a rule can cite multiple instruments. Store provenance at the smallest practical rule level.

## 3. Rule lifecycle

**Draft → Validated → Simulated → Legal reviewed → Finance/actuarial reviewed (when applicable) → Approved → Scheduled → Active → Superseded → Archived**

- Draft rules are editable and never used for production calculations.
- Validation checks schema, missing sources, invalid dates, unsupported operators, dependency references and conflicting applicability.
- Simulation runs against synthetic or approved masked test fixtures and produces explainable outputs.
- Approval binds to the exact immutable pack hash.
- Activation is scheduled and controlled; an active pack is never edited in place.
- A correction creates a new version and an explicit effective-date strategy.
- Emergency suspension blocks new calculations using the pack but does not rewrite historical calculation evidence.

## 4. Deterministic evaluation context

Every evaluation receives an explicit context, including:
- Rule-pack ID and version (or a resolver result pinned to one version).
- Evaluation date and legally relevant event date(s).
- Jurisdiction and scheme.
- Subject attributes required by the rule, with source and verification status.
- Monetary values with currency and decimal precision.
- Calendar, time zone and date semantics.
- Prior periods/history needed for the rule.
- Requested operation and calculation purpose.

The output contains:
- Selected rule IDs and versions.
- Input facts and their source references.
- Intermediate values and formula trace.
- Rounding and currency treatment.
- Warnings, missing evidence and excluded rules.
- Final result and decision status.
- Engine version, timestamp and deterministic execution identifier.

The same pinned engine version, pack version and input snapshot must produce the same result.

## 5. Safe expression model

Use a constrained, typed expression language / AST. Do not use C#, JavaScript, SQL, reflection, shell, dynamic assemblies, or arbitrary administrator-supplied code as rule expressions.

Initial allowed constructs:
- Typed literals: decimal, integer, boolean, date, duration, currency and enumerations.
- Named, schema-declared input facts.
- Arithmetic with explicit decimal semantics.
- Comparisons and boolean operators.
- Conditional expressions.
- Bounded collection operations over declared input sets.
- Approved domain functions such as service-period calculation, calendar-day counting and rounding policy application.

Prohibited constructs:
- Network, file-system, process or environment access.
- Reflection, dynamic type loading or external code execution.
- Unbounded loops, recursion or arbitrary function definitions.
- Direct database queries.
- Reading secrets or unrelated personal records.
- Implicit currency conversion or floating-point arithmetic.

Every expression has static type checking, maximum complexity, evaluation timeout and resource limits. Domain functions are versioned and reviewed like application code.

## 6. Legal time and precedence

- Distinguish publication date, commencement date, effective date, event date, assessment period and processing date.
- Model inclusive/exclusive date boundaries explicitly.
- Support prospective, retroactive and transitional rules only when the institution's approved legal interpretation says so.
- Do not infer precedence from file upload time or database insertion order.
- If two rules overlap for the same applicability scope and no explicit precedence resolves them, reject activation.
- Preserve the selected rule version on every calculation, claim decision and assessment.

## 7. Calculation and financial controls

- Use decimal numeric types with explicit scale; never IEEE floating point for money.
- Require currency and rounding policy for every monetary operation.
- Keep calculation output separate from financial posting.
- A calculation is a proposal/evidence record until authorized workflow and ledger controls accept it.
- Posting is idempotent and references the calculation snapshot and approval.
- Recalculation creates a new run and, if approved, an adjustment; it does not overwrite an existing posted transaction.
- Support separate insurance branches/funds where configured, without assuming a universal fund structure.

## 8. Simulation and testing

Each rule pack must include:
- Happy-path examples.
- Lower/upper boundary tests.
- Effective-date transition tests.
- Missing/invalid input tests.
- Currency and rounding tests.
- Conflicting-rule tests.
- Regression tests against prior approved cases.
- Transitional/grandfathering tests where applicable.

Simulation reports show selected rule, excluded alternatives, formula trace, before/after differences and impact counts. Production activation requires the required test suite to pass and approvals to match the exact pack hash.

## 9. Integration with modules

- Coverage and contribution modules call the engine through versioned application contracts.
- Benefits and claims modules request eligibility/formula evaluation and retain the decision evidence.
- Compliance modules use approved penalty/deadline rules.
- Finance receives only approved calculation/posting instructions, not raw editable formulas.
- Reports identify the rule-pack version used.

## 10. Fail-safe behavior

If the rule pack is missing, expired, suspended, ambiguous, unapproved or incompatible, the engine returns a typed blocked/needs-review result. It must not silently fall back to another country's rules, product defaults, a previous rate, or a guessed formula.

## 11. Acceptance criteria

- [ ] No country-specific rate/formula is compiled into the universal core.
- [ ] Rules have authoritative provenance, jurisdiction, scope, version and effective dates.
- [ ] Active packs are immutable and approval is bound to content hash.
- [ ] Unsafe expressions and unbounded evaluation are rejected.
- [ ] Evaluation results are deterministic and explainable.
- [ ] Conflicting or ambiguous rules block activation.
- [ ] Every calculation stores a pinned rule-pack and engine version.
- [ ] Missing/invalid rules block legal calculations rather than falling back.
- [ ] Calculation and financial posting are separate, auditable steps.
- [ ] Retroactive changes use controlled recalculation and adjustment workflows.
