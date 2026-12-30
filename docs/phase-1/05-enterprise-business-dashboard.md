# Enterprise Business Dashboard — Frontend Foundation

## Status

The dashboard is a presentation and interaction foundation. Its current metrics, task rows, and activity feed are synthetic demonstration fixtures. They are not connected to operational records and must not be used for contribution collection, benefit eligibility, pension decisions, accounting, or institutional reporting.

## Product scope

The business dashboard is the institution-wide operational landing page for one independently deployed institution. It provides role-filtered visibility in later phases; it does not introduce multi-tenancy or cross-institution aggregation.

### Dashboard areas

- Institutional KPIs: insured persons, registered employers, contribution collections, and beneficiaries.
- Operational trend visualization with selectable periods.
- Workflow queues: in progress, awaiting approval, and overdue SLA items.
- Work queue with search and CSV export of the currently visible synthetic sample.
- Recent activity feed.
- Quick navigation to insured persons, employers, contributions, benefits, service requests, reports, and audit.
- Responsive RTL layout, with a mobile-first navigation experience.

## Frontend implementation

- Next.js App Router page at `apps/web/src/app/page.tsx`.
- Interactive dashboard at `apps/web/src/components/dashboard/business-dashboard.tsx`.
- Main navigation extended in `apps/web/src/components/layout/sidebar.tsx`.
- Known route placeholders registered in `apps/web/src/app/[section]/page.tsx`.
- Existing IBM Plex Sans Arabic typography, dark design tokens, keyboard focus treatment, and reduced-motion rules are retained.
- The trend chart is rendered as lightweight SVG; no chart dependency is introduced.
- Search, period selection, activity expansion, notification dismissal, and CSV export are client-side interactions.

## API boundary and next full-stack milestone

The dashboard currently displays an explicit **not connected to API** status. The following read-only API contracts must be implemented before synthetic fixtures are replaced:

- `GET /api/v1/dashboard/overview?period=30d`
- `GET /api/v1/dashboard/work-queue?status=&q=&page=&pageSize=`
- `GET /api/v1/dashboard/activity?cursor=&pageSize=`

The response must include an explicit data-as-of timestamp, currency code, configured currency precision, and source/aggregation metadata. Metrics must be calculated from approved domain records and scoped by the authenticated user's organization scopes and permissions.

### Data integrity requirements

- Do not fabricate operational values when the API is unavailable; show an unavailable/empty state.
- Do not use floating-point types for monetary values.
- Contribution totals and benefit totals must come from their respective bounded contexts and approved accounting rules.
- Avoid exposing personal data in aggregate endpoints.
- Apply authorization at the API layer; hiding a navigation item is not authorization.
- Audit access to sensitive operational records according to the platform audit policy.
- Use synthetic fixtures only in local/demo environments and mark them visibly.

## Delivery sequence

1. Dashboard UI foundation and responsive navigation.
2. Dashboard read models and API contracts.
3. Authentication-aware frontend API client and error/loading/empty states.
4. Insured-person and employer registry modules.
5. Contribution collection and reconciliation workflows.
6. Benefits and pension case management.
7. Reports, audit views, accessibility and performance verification.
