# Product Foundation and Delivery Plan

**Execution mode:** Sequential, evidence-first  
**Branch:** `docs/phase-0-discovery-foundation`  
**Implementation status:** Generic product architecture and synthetic-data implementation may proceed; institution-specific legal rules and live financial operations stay gated

## Work sequence

1. **Repository and governance foundation**
   - Establish public-repository safety rules, contribution workflow, documentation structure and synthetic-data-only policy.
   - Verify default branch and ensure all work remains on a feature/documentation branch.
2. **Reusable product and configuration architecture**
   - Define one institution per installation; no multi-tenant SaaS model.
   - Define the singleton institution profile, jurisdiction, localization, calendars, currencies, numbering and organization.
   - Define typed configuration packages, immutable versions, validation, approval, activation and audit.
   - Define module manifests, dependency-aware activation, compatibility and safe retirement.
   - Define versioned, effective-dated legal rule packs and a constrained deterministic expression engine.
   - Define configurable workflows, approvals, delegation, SLA calendars and in-flight version pinning.
3. **Generic platform implementation**
   - Implement installation bootstrap and singleton institution profile.
   - Implement identity/access, organization, configuration package and audit foundations.
   - Implement module catalogue and dependency validation.
   - Implement safe rule-evaluation infrastructure with neutral synthetic rules only.
   - Implement workflow infrastructure with synthetic process definitions.
   - Do not activate any institution-specific legal calculation or financial posting.
4. **Optional institution-specific configuration**
   - Select the target institution only when its implementation is authorized.
   - Collect certified legal instruments, operational procedures, forms and policy decisions.
   - Keep existing Yemen research as optional reference material; do not bake it into universal product behavior.
   - Activate a real institution's rule pack only after its legal, finance/actuarial and executive approvals.
5. **Institution and operating model configuration**
   - Confirm mandate, organization chart, branches, delegations, roles, approval matrix and service catalogue.
   - Map institution-specific process maps, forms, branch responsibilities, approval paths and service policies as configuration.
6. **Data and records architecture**
   - Inventory systems, registers, spreadsheets, paper archives, identifiers, data owners, quality, retention and migration constraints.
   - Produce a conceptual dictionary and migration principles.
7. **Security and deployment architecture**
   - Classify data, identify legal residency requirements, map trust boundaries, threat model, IAM, audit, encryption, backup/DR, branch connectivity and integration controls.
8. **Product and UX design**
   - Validate personas, service journeys, Arabic RTL / English LTR, accessibility, responsive requirements, assisted service and usability targets.
9. **Architecture and delivery baseline**
   - Review modular boundaries, API contracts, data architecture, integration strategy, financial controls, observability, testing and release strategy.
   - Finalize PRD, ADRs, capability specifications, risk register and phased rollout plan.
10. **Product foundation review**
   - Present evidence, open issues and acceptance checklist to the institution's authorized steering body.
   - Proceed to Phase 1 only after required foundation approvals.

## Quality and approval gates

- Every material requirement traces to a source, stakeholder or explicitly labeled assumption.
- Every activated institution-specific legal rule traces to that institution's approved source and authorization; generic product code remains jurisdiction-neutral.
- Every high-risk design decision has an owner and documented rationale.
- No production data, production integrations or deployment are used during generic foundation work.
- Each documentation change is peer-reviewed through a pull request.
- Configuration, legal rules and workflows are versioned, validated and auditable.


## Phase 1 implementation sequence — 30 December 2026

1. **API and validation foundation**
   - Use ASP.NET Core Minimal APIs, typed contracts, Problem Details and generated OpenAPI.
   - Validate package type, schema version, version number, effective dates and JSON payload through registered validators.
   - Keep validation stateless until package persistence and identity controls are ready.
2. **PostgreSQL persistence foundation**
   - Use EF Core 10 with Npgsql 10 and explicit PostgreSQL mappings.
   - Enforce one installation record and at most one institution profile per installation with unique constraints and a singleton check constraint.
   - Apply migrations only through a controlled deployment workflow; never migrate production automatically at startup.
3. **Institution setup**
   - Validate country code, jurisdiction, language and time-zone values supplied by the institution.
   - Create only a draft profile in a serializable transaction.
   - Keep public bootstrap endpoints disabled until authentication and authorization are implemented.
4. **Module lifecycle safety**
   - Resolve dependencies before installation/activation.
   - Require reviewed migration plans and approvals for install, activation and retirement.
   - Block retirement while active dependents remain; retired is terminal.
5. **Frontend foundation**
   - Build an Arabic RTL Next.js App Router workspace with shadcn/ui-compatible primitives, Tailwind CSS v4 semantic tokens and responsive desktop/mobile navigation.
   - Keep preview data explicitly disconnected from API data.
   - Keep static dashboard content server-rendered and isolate route-state client components to navigation.
6. **Verification gates**
   - Run .NET restore/build/test against disposable PostgreSQL 17.
   - Run frontend lint, typecheck and production build.
   - Verify browser viewports, keyboard navigation, contrast and screen-reader states before production approval.
   - Keep Identity/RBAC, production provisioning and live insurance calculations approval-gated.
