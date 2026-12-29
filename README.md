# Universal Social Insurance Management System

**Product direction:** A reusable, configurable social-insurance administration system, deployed as one independent installation for one institution.

This repository contains the product foundation for a full-scope social-insurance management system. Each installation serves **one institution only**. The product is reusable across countries and institutions by configuring the institution profile, jurisdiction, legal rule packs, operating model, currencies, languages, workflows, and enabled modules. It is not a multi-tenant SaaS platform.

> **Project status:** Phase 0 — Discovery & Foundation. No production application code has been approved or implemented yet.

## Approved project settings

- Repository: `gosi-aden` (repository name retained; product is jurisdiction-neutral)
- Deployment model: one institution per independent installation (single tenant)
- Reuse model: configuration-driven product with institution-specific profiles and versioned rule packs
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

1. Define a jurisdiction-neutral core social-insurance domain and reusable module architecture.
2. Define an institution setup/configuration model for country, jurisdiction, legal regime, currency, language, calendar, organization, branches, and operational policies.
3. Design versioned, effective-dated legal rule packs and configurable workflows without hardcoding one country's law.
4. Map the full reusable capability set, optional modules, extension points, roles, records, integrations, and data ownership.
5. Define security, privacy, deployment, and data-isolation controls for a single institution per installation.
6. Produce a reviewable product requirements baseline, capability map, ADRs, risk register, and implementation roadmap.

## Legal and policy boundary

No country's contribution rate, wage base, eligibility rule, pension formula, penalty, deadline, or benefit rule is a universal product constant. The product will provide a configurable rule engine and illustrative setup templates. Each institution supplies and approves its own legal rule pack before activating calculations. The current Yemen research documents are optional reference material only; they do not constrain the reusable core or block generic product architecture.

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
- [Aden process and forms catalogue — optional reference](docs/phase-0/11-aden-process-and-forms-catalogue.md)

## Current gate

**Product architecture and implementation may proceed using generic domain models and synthetic data.** Institution-specific legal calculations and live financial operations remain disabled until that institution's rule pack and operational controls are configured and approved.
