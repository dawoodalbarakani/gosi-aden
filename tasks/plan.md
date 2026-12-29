# Product Foundation and Delivery Plan

**Execution mode:** Sequential, evidence-first  
**Branch:** `docs/phase-0-discovery-foundation`  
**Implementation status:** Generic product architecture and synthetic-data implementation may proceed; institution-specific legal rules and live financial operations stay gated

## Work sequence

1. **Repository and governance foundation**
   - Establish public-repository safety rules, contribution workflow, documentation structure, and synthetic-data-only policy.
   - Verify default branch and ensure all work remains on a feature/documentation branch.
2. **Reusable product and configuration architecture**
   - Define one institution per installation; no multi-tenant SaaS model.
   - Define institution profile, jurisdiction, localization, currencies, calendars, numbering, organizational structure, module catalogue and dependency-aware activation.
   - Define universal core domain versus configurable institutional policy.
   - Define versioned, effective-dated legal rule packs and safe formula/rule evaluation.
3. **Optional institution-specific legal setup**
   - Legal-document retrieval for a selected institution is optional configuration work, not a prerequisite for the jurisdiction-neutral core.
   - Keep existing Yemen research as a reference pack only; do not bake it into universal product behavior.
   - Build rule-pack schemas and approval lifecycle with synthetic examples; activate a real institution's pack only after its own authorization.
4. **Institution and operating model configuration model**
   - Confirm mandate, organization chart, branch list, delegations, roles, approval matrix, and service catalogue.
   - Model institution-specific process maps, forms, branches, approval paths, and service policies as configurable profiles. Existing Aden catalogue is one optional reference.
   - Map current-state processes and exception paths.
5. **Data and records architecture**
   - Inventory systems, registers, spreadsheets, paper archives, identifiers, data owners, quality, retention, and migration constraints.
   - Produce a conceptual dictionary and migration principles.
6. **Security and deployment architecture**
   - Classify data, identify legal residency requirements, map trust boundaries, threat model, IAM, audit, encryption, backup/DR, branch connectivity, and integration controls.
7. **Product and UX design**
   - Validate personas, service journeys, Arabic RTL / English LTR, accessibility, responsive requirements, assisted service, and usability targets.
8. **Architecture and delivery baseline**
   - Review modular boundaries, API contracts, data architecture, integration strategy, financial controls, observability, testing, and release strategy.
   - Finalize PRD, ADRs, capability specifications, risk register, and phased rollout plan.
9. **Product foundation review**
   - Present evidence, open issues, and acceptance checklist to the institution's authorized steering body.
   - Proceed to Phase 1 only after written approval.

## Quality and approval gates

- Every material requirement traces to a source, stakeholder, or explicitly labeled assumption.
- Every activated institution-specific legal rule traces to that institution's approved source and authorization; generic product code remains jurisdiction-neutral.
- Every high-risk design decision has an owner and documented rationale.
- No production data, production integrations, or deployment are used during this phase.
- Each documentation change is peer-reviewed through a pull request.
