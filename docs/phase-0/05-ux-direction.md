# UX and Design Direction

**Status:** Initial proposal; user research and institutional brand approval are pending.

## Product experience

A government-grade enterprise service with clear hierarchy, high information integrity, accessible forms, traceable case status, and predictable workflows. Avoid consumer-app patterns that obscure approvals, financial details, or evidence.

## Primary audiences

- Institutional staff: operational dashboards, queues, search, approvals, exceptions, audit.
- Employers and accountants: organization profile, worker records, monthly declarations, invoices, payments, certificates, objections.
- Insured persons: insurance number, employment history, wage/contribution history, correction requests, certificates, claims.
- Retirees and beneficiaries: claim status, payment history, eligibility information, beneficiary evidence, support.
- Public visitors: service descriptions, requirements, branch directory, announcements, contact.

## Language and direction

- Arabic-first with correct RTL semantics and layout.
- English LTR support for selected users and content.
- Use logical CSS properties; isolate mixed-direction identifiers, dates, numbers, URLs, and reference codes.
- Mirror only directional icons; do not blindly flip all iconography.
- Validate Arabic font coverage, line-height, numerals, tables, charts, dialogs, pagination, and navigation in both directions.

## Responsive strategy

- Staff workspaces: desktop-first information density, but usable on tablet.
- Employer and individual self-service: mobile-first, with clear assisted-service fallbacks.
- Test at 320–375, 390–430, 768, 1024–1440, and wider desktop widths.
- Tables should have deliberate responsive behavior (column priority, horizontal scroll, detail drawer, or alternate cards); never silently hide legally relevant values.

## Accessibility and interaction quality

Target WCAG 2.2 AA, subject to formal validation:
- Keyboard-operable navigation and controls.
- Visible focus states and meaningful accessible names.
- Explicit labels, help text, validation, and error recovery.
- Sufficient contrast and non-color status indicators.
- Reduced-motion support and touch target sizing.
- Loading, empty, error, success, pending, rejected, and disabled states.
- Clear distinction between estimates, submitted requests, reviewed decisions, and final approved entitlements.

## Proposed visual style

Use a restrained enterprise dashboard system. The earlier exploratory direction was a navy-led institutional palette with warm neutral surfaces and a restrained accent; final brand colors, Arabic typography, and component library must be approved with institutional stakeholders.

## Validation required

Conduct interviews and usability tests with staff, employers, insured persons, retirees, and people using assistive technologies. Do not use real case files or personal records in research prototypes.
