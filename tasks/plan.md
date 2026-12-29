# Phase 0 Execution Plan

**Execution mode:** Sequential, evidence-first  
**Branch:** `docs/phase-0-discovery-foundation`  
**Implementation status:** No application code until Phase 0 exit approval

## Work sequence

1. **Repository and governance foundation**
   - Establish public-repository safety rules, contribution workflow, documentation structure, and synthetic-data-only policy.
   - Verify default branch and ensure all work remains on a feature/documentation branch.
2. **Legal discovery**
   - Obtain certified Law 26/1991, Law 16/2008, all later amendments (including the 2016 reference), implementing regulations, circulars, board resolutions, and legal opinions.
   - Maintain the provisional [article evidence matrix](../docs/phase-0/10-legal-article-evidence-matrix.md), clearly separating located base-text provisions from unresolved amendments.
   - Produce an Aden applicability matrix and versioned legal rule inventory.
3. **Institution and operating model discovery**
   - Confirm mandate, organization chart, branch list, delegations, roles, approval matrix, and service catalogue.
   - Use the provisional [Aden process and forms catalogue](../docs/phase-0/11-aden-process-and-forms-catalogue.md) to drive official-form requests and process-owner walkthroughs.
   - Map current-state processes and exception paths.
4. **Data and records discovery**
   - Inventory systems, registers, spreadsheets, paper archives, identifiers, data owners, quality, retention, and migration constraints.
   - Produce a conceptual dictionary and migration principles.
5. **Security and hosting discovery**
   - Classify data, identify legal residency requirements, map trust boundaries, threat model, IAM, audit, encryption, backup/DR, branch connectivity, and integration controls.
6. **Product and UX discovery**
   - Validate personas, service journeys, Arabic RTL / English LTR, accessibility, responsive requirements, assisted service, and usability targets.
7. **Architecture and delivery baseline**
   - Review modular boundaries, API contracts, data architecture, integration strategy, financial controls, observability, testing, and release strategy.
   - Finalize PRD, ADRs, capability specifications, risk register, and phased rollout plan.
8. **Phase 0 approval**
   - Present evidence, open issues, and acceptance checklist to the institution's authorized steering body.
   - Proceed to Phase 1 only after written approval.

## Quality and approval gates

- Every material requirement traces to a source, stakeholder, or explicitly labeled assumption.
- Every legal rule traces to an authenticated instrument and approval record.
- Every high-risk design decision has an owner and documented rationale.
- No production data, production integrations, or deployment are used during this phase.
- Each documentation change is peer-reviewed through a pull request.
