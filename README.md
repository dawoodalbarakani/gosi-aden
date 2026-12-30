# Universal Social Insurance Management System

**Product direction:** A reusable, configurable social-insurance administration system, deployed as one independent installation for one institution.

This repository contains the product foundation for a full-scope social-insurance management system. Each installation serves **one institution only**. The product is reusable across countries and institutions by configuring the institution profile, jurisdiction, legal rule packs, operating model, currencies, languages, workflows, and enabled modules. It is not a multi-tenant SaaS platform.

> **Project status:** Product architecture and configuration specifications are being defined. Generic implementation may use synthetic data; institution-specific legal calculations and live financial operations remain approval-gated.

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

## Product invariants

1. One installation serves one institution; no shared multi-tenant runtime or tenant selector.
2. The institution can have many branches, departments, service centres, funds and organizational units.
3. Another institution reuses the product through its own independent deployment, database, storage, secrets, identity configuration and lifecycle.
4. No country's legal rules are universal constants. Each institution configures and approves its own jurisdiction-specific rule packs.
5. Optional modules are activated through a validated dependency graph; disabling a module never silently deletes its data.
6. Active configuration, legal rules and workflow definitions are versioned, immutable snapshots with approval evidence.
7. Generic development uses synthetic data. Legal calculations and financial postings remain blocked until required institution approvals exist.

## Phase 0 objectives

1. Define a jurisdiction-neutral core social-insurance domain and reusable module architecture.
2. Define a singleton institution profile and setup lifecycle.
3. Define localization, calendars, currencies, numbering, organization and operational configuration.
4. Define dependency-aware module activation and safe module retirement.
5. Define versioned, effective-dated legal rule packs and a constrained expression engine.
6. Define configurable workflows, approval matrices, delegations, service targets and document templates.
7. Define security, privacy, deployment, data governance and audit controls.
8. Produce a reviewable product requirements baseline, capability map, ADRs, risk register and implementation roadmap.

## Legal and policy boundary

No country's contribution rate, wage base, eligibility rule, pension formula, penalty, deadline or benefit rule is a universal product constant. The product provides a configurable rule engine and illustrative neutral setup templates. Each institution supplies and approves its own legal rule pack before activating calculations. Existing Yemen research is optional reference material only; it does not constrain the reusable core.

## Repository workflow

- Never commit directly to `main`.
- Use `docs/*`, `feat/*`, `fix/*` or `security/*` branches.
- Open pull requests for every change; use draft PRs for work in progress.
- Require review and passing checks before merging.
- Do not use real personal or institutional production data in issues, PRs, fixtures, logs, screenshots or test output.

## Product specifications

- [Discovery and scope](docs/phase-0/00-discovery-and-scope.md)
- [Capability map](docs/phase-0/02-capability-map.md)
- [Architecture decisions](docs/phase-0/03-architecture-decisions.md)
- [Security and data governance](docs/phase-0/04-security-data-governance.md)
- [UX direction](docs/phase-0/05-ux-direction.md)
- [Risk register](docs/phase-0/06-risk-register.md)
- [Acceptance checklist](docs/phase-0/07-acceptance-checklist.md)
- [Domain and data discovery](docs/phase-0/08-domain-data-discovery.md)
- [Institution configuration blueprint](docs/phase-0/12-institution-configuration-blueprint.md)
- [Module catalogue and lifecycle](docs/phase-0/13-module-catalogue-and-lifecycle.md)
- [Legal rules engine specification](docs/phase-0/14-legal-rules-engine-specification.md)
- [Workflow and approval configuration](docs/phase-0/15-workflow-and-approval-configuration.md)
- [Research sources](docs/research/sources.md)
- [Public web research log](docs/phase-0/09-public-web-research.md)
- [Legal article evidence matrix — optional jurisdiction reference](docs/phase-0/10-legal-article-evidence-matrix.md)
- [Aden process and forms catalogue — optional reference](docs/phase-0/11-aden-process-and-forms-catalogue.md)
- [Configuration and module data model](docs/phase-0/16-configuration-data-model.md)
- [Configuration and module API contracts](docs/phase-0/17-configuration-api-contracts.md)

## Developer quickstart

Prerequisites: .NET 10 SDK, PostgreSQL 17+ for the API, and Node.js 22+ with npm for the web application.

```bash
dotnet restore SocialInsurance.sln
dotnet build SocialInsurance.sln --configuration Release
dotnet test SocialInsurance.sln --configuration Release
dotnet tool restore
dotnet run --project src/Platform.Api/Platform.Api.csproj

cd apps/web
npm install
npm run dev
```

Initial platform endpoints:
- `GET /health/live` — process liveness, independent of PostgreSQL.
- `GET /health/ready` — readiness; HTTP 503 until PostgreSQL is configured and reachable.
- `GET /api/v1` — product metadata and single-institution deployment mode.
- `GET /openapi/v1.json` — generated OpenAPI document (enabled by default in Development).
- `GET /docs` — interactive Swagger UI (enabled by default in Development).
- `POST /api/v1/configuration/validate` — validate an institution configuration payload without persisting or activating it.
- `GET /api/v1/employers` — permission-protected employer search and pagination.
- `GET /api/v1/employers/{id}` — permission-protected employer detail.
- `POST /api/v1/employers` — permission-protected employer registration; new records always start in `pending_review`.
- `GET /api/v1/insured` — permission-protected insured-person search and pagination.
- `GET /api/v1/insured/{id}` — permission-protected insured-person detail.
- `POST /api/v1/insured` — permission-protected insured-person registration; requires an in-scope organization unit and new records always start in `pending_review`.\n- `GET /api/v1/organization-units` and `GET /api/v1/organization-units/{id}` — permission- and organization-scope-protected hierarchy reads.\n- `POST /api/v1/organization-units` — create a configurable organization unit under an active parent; requires `organization.units.manage`.
- `GET /api/v1/employment-review/queue` — permission-protected pending employment review queue.
- `GET /api/v1/employment-review/{id}/history` — permission-protected employment lifecycle audit history.
- `POST /api/v1/employments/{id}/lifecycle` — versioned lifecycle transitions; requires a verified local actor and `employment.manage`.

The API has an EF Core/Npgsql persistence foundation, configuration validation, institution setup, OIDC/JWT authentication, local identity resolution, permission and typed organization-scope authorization, and identity audit persistence. A configurable organization hierarchy and closure-table query predicates now scope employer, insured-person and employment reads/writes; employment access also requires scope over both linked master records. PostgreSQL integration tests verify that a branch cannot read or mutate another branch's records. Employment lifecycle transitions write transactionally coupled audit events, with separation-of-duties checks, reasoned rejection, a protected review queue and protected event-history API. Remaining production gates include frontend OIDC sign-in/token acquisition, audited scope provisioning, scope-aware future modules/reports/exports/background jobs, field-level privacy controls, and independent security review. Do not expose the current slice as a production service.

### API documentation

Swagger UI is served at `/docs` and consumes the ASP.NET Core-generated OpenAPI document at `/openapi/v1.json`. Documentation is enabled by default only in Development. To enable it in another environment, set `ApiDocumentation__Enabled=true`; production exposure should be restricted by the institution's approved access-control or ingress policy. Swagger's **Authorize** control accepts an existing OIDC-issued Bearer JWT; it does not issue tokens or bypass API authorization.

To apply the initial migration to a disposable or approved target database, configure `ConnectionStrings__Platform` and run:

```bash
dotnet tool restore
dotnet ef database update --project src/Platform.Infrastructure/Platform.Infrastructure.csproj --startup-project src/Platform.Api/Platform.Api.csproj
```

Never run this against a production database without the institution's release approval, verified backup and migration review.

## Phase 1 implementation notes

- [PostgreSQL persistence foundation](docs/phase-1/01-postgresql-persistence-foundation.md)
- [Frontend design system](docs/phase-1/02-frontend-design-system.md)
- [Institution setup service](docs/phase-1/03-institution-setup-service.md)
- [Frontend design review](docs/phase-1/04-frontend-design-review.md)
- [Business dashboard experience](docs/phase-1/05-business-dashboard-experience.md)
- [Employer registry design](docs/phase-1/06-employer-registry-design.md)
- [Insured person registry](docs/phase-1/07-insured-person-registry.md)
- [API documentation and Swagger UI](docs/phase-1/10-api-documentation-swagger-ui.md)\n- [Organizational structure and data-scope enforcement](docs/phase-1/11-organizational-structure-and-scope-model.md)

## Web application

The Next.js application is located in `apps/web`. It uses React, TypeScript, Tailwind CSS v4 and shadcn/ui-compatible components. The Arabic RTL dashboard and registry workspaces use API-backed states; no synthetic or preview data is presented as live institutional data. The organization workspace manages the configurable hierarchy. Browser API access still requires a trusted bearer token; frontend OIDC session acquisition is not yet implemented.

```bash
cd apps/web
npm install
npm run lint
npm run typecheck
npm run build
```

## Current implementation gate

Generic platform components, configuration schemas, module manifests, workflow infrastructure and safe rule-engine infrastructure may be implemented with synthetic fixtures. Institution-specific legal rule activation, contribution/benefit calculations and live financial posting remain disabled until the institution's sources, configuration, approvals and operational controls are validated.
