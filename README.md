# GOSI Aden

**GOSI Aden** is the discovery and foundation workspace for a proposed institutional social-insurance management platform and digital services for the Public Corporation for Social Insurance — Aden.

> **Project status:** Phase 0 — Discovery & Foundation. No production application code has been approved or implemented yet.

## Approved project settings

- Repository: `gosi-aden`
- Visibility: Public
- Hosting direction: Hybrid (deployment topology remains subject to institutional security and legal approval)
- Scope: Full enterprise platform
- Backend direction: ASP.NET Core Web API / C#
- Database direction: PostgreSQL
- Delivery model: Modular monolith, API-first, feature branches and pull requests
- Primary experience: Arabic RTL; English LTR support is planned

## Important public-repository notice

This repository is public for collaboration and transparent planning. **Public visibility does not mean open-source licensing.** No license has been granted. Do not commit real insured-person data, employer records, payrolls, identity documents, pension files, internal correspondence, credentials, infrastructure details, or non-public institutional documents.

Use synthetic fixtures only. Keep secrets outside source control.

## Phase 0 objectives

1. Establish verified institutional, legal, operational, and technical requirements.
2. Obtain and review authoritative legislation, amendments, executive regulations, circulars, and binding institutional decisions applicable in Aden.
3. Map business capabilities, workflows, roles, records, integrations, and data ownership.
4. Define target architecture, security and privacy controls, migration approach, and hybrid hosting constraints.
5. Produce a reviewable PRD, capability map, ADRs, risk register, and implementation plan before feature development.

## Legal and policy boundary

No contribution rate, wage base, eligibility rule, pension formula, penalty, deadline, benefit, or retroactive rule is approved by this repository. Such rules must be versioned, sourced to an authenticated legal instrument, reviewed by authorized institutional legal and actuarial owners, and approved before implementation.

The legal register in [docs/phase-0/01-legal-register.md](docs/phase-0/01-legal-register.md) records the current research findings and unresolved questions.

## Repository workflow

- Never commit directly to `main`.
- Use `docs/*`, `feat/*`, `fix/*`, or `security/*` branches.
- Open pull requests for every change; use draft PRs for work in progress.
- Require review and passing checks before merging.
- Do not use real personal or institutional production data in issues, PRs, fixtures, logs, screenshots, or test output.

## Phase 0 documents

- [Discovery and scope](docs/phase-0/00-discovery-and-scope.md)
- [Legal register](docs/phase-0/01-legal-register.md)
- [Capability map](docs/phase-0/02-capability-map.md)
- [Architecture decisions](docs/phase-0/03-architecture-decisions.md)
- [Security and data governance](docs/phase-0/04-security-data-governance.md)
- [UX direction](docs/phase-0/05-ux-direction.md)
- [Risk register](docs/phase-0/06-risk-register.md)
- [Acceptance checklist](docs/phase-0/07-acceptance-checklist.md)
- [Research sources](docs/research/sources.md)
- [Public web research log](docs/phase-0/09-public-web-research.md)
- [Legal article evidence matrix](docs/phase-0/10-legal-article-evidence-matrix.md)
- [Aden process and forms catalogue](docs/phase-0/11-aden-process-and-forms-catalogue.md)

## Current gate

**Discovery only.** No production schema, benefit calculation engine, contribution posting, payment integration, migration, or deployment should begin until the legal, operational, data, security, and architecture gates are reviewed and approved by the institution.
