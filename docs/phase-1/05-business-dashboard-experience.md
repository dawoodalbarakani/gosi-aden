# Business Dashboard Experience

## Purpose

The business dashboard is the operational landing page for one independently deployed social-insurance institution. It provides an executive overview, work queues, operational signals and navigation into domain modules. It is not a multi-institution or multi-tenant console.

## Experience architecture

- Arabic-first RTL, with English LTR support through the shared locale direction.
- Responsive institutional shell: desktop navigation, compact mobile navigation and persistent page context.
- Executive KPI cards, period-based trends, workflow summary, task queue, recent activity and high-frequency module shortcuts.
- Keyboard-visible focus, semantic landmarks, descriptive labels and reduced-motion support.
- A restrained institutional visual language: deep navy surfaces, teal primary action, high-contrast typography and compact data density.
- IBM Plex Sans Arabic and IBM Plex Sans typography.
- Currency labels must be supplied by the active institution's configuration. Generic UI must not assume YER, SAR, USD or another jurisdiction's currency.

## Data integrity boundary

The dashboard currently uses an explicitly labelled synthetic preview dataset. Values, tasks, activity entries, trend percentages and workflow counts are not operational facts and must never drive a financial, eligibility, pension or compliance decision.

When the dashboard API is connected:
1. Every metric must carry a definition, unit/currency, aggregation period, as-of timestamp and source status.
2. Financial values must use decimal-safe backend representations and institution-configured currency precision.
3. Counts and totals must respect the caller's validated local identity and organization data scope.
4. Empty, unavailable, stale and partial data must be distinct UI states; never replace missing values with fabricated zeroes.
5. Dashboard queries must be read-only, bounded by date range and indexed aggregation paths.
6. Activity feeds must use authorized, redacted audit projections; never expose secrets or unrestricted personal data.
7. Trend comparisons must compare equivalent periods and expose the comparison basis.

## Planned API contract

`GET /api/v1/dashboard/overview?period=30d`

Response envelope:
- `asOf`: UTC timestamp for the snapshot.
- `dataStatus`: `live`, `partial`, `unavailable` or `demo`.
- `currency`: institution-configured ISO 4217 code and display precision, nullable when not configured.
- `metrics`: typed count and monetary measures with current value, previous-period value and optional percentage change.
- `workflowSummary`: counts by approved workflow state and SLA bucket.
- `tasks`: caller-visible assignments only, with due date, priority and status.
- `activity`: redacted, authorized recent events with stable identifiers and timestamps.
- `diagnostics`: machine-readable non-sensitive reasons for partial or unavailable sections.

The API must not expose mock data in production. Demo fixtures are permitted only in explicit Development/demo mode and must be visibly labelled by the API and UI.

## Current implementation

- The Next.js dashboard is a frontend preview with synthetic fixtures.
- Date display is locale-formatted at runtime.
- Currency copy is jurisdiction-neutral and refers to the configured institution currency.
- No production API connection, financial aggregation, authorization-filtered task feed or live activity feed is claimed.
- Domain modules and backend dashboard aggregation remain separate implementation milestones.

## Acceptance criteria

- Desktop, tablet and mobile layouts remain usable without horizontal page overflow.
- RTL reading order and keyboard navigation are preserved.
- Reduced-motion preference is respected.
- Demo state is unmistakable and no demo metric is represented as live data.
- Currency and date formatting are not hardcoded to Yemen or another jurisdiction.
- API errors, missing configuration and empty datasets have explicit states.
- Backend authorization and data-scope filtering are tested independently of frontend rendering.