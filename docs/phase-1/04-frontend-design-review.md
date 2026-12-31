# Frontend Design Review — Initial Dashboard

**Review mode:** Source-level creative design and design-system review  
**Verdict:** Approved as a clearly labelled design preview; not approved for production operation.

## Scope inspected

- Next.js App Router root layout and dashboard.
- Desktop sidebar and mobile bottom navigation.
- Shared button, card, badge and separator primitives.
- RTL theme tokens and responsive composition.
- Preview copy and unfinished-section behavior.

## Quality pillar 1 — Frictionless insight to action

**Positive**
- One dominant setup action is visually clear.
- Institution setup steps are grouped into a readable sequence.
- Desktop and mobile navigation expose the principal product areas.
- Unfinished routes disclose that operational workflows are not implemented.

**Follow-up**
- The setup CTA currently leads to a placeholder route. Replace it with the authenticated institution wizard when the API and identity flow are ready.
- Add breadcrumbs and route-specific page titles as each module is implemented.

## Quality pillar 2 — Quality is craft

**Positive**
- Arabic RTL is applied at the document root.
- Desktop navigation moves to a fixed mobile bottom navigation at the large breakpoint.
- Semantic sections, labelled navigation, a skip link and visible keyboard focus are present.
- Semantic color tokens centralize the dark palette.
- Server Components are used for the dashboard; client components are limited to active-route navigation.
- Icons are imported by explicit names rather than broad barrel aggregation.

**Not yet verified**
- Browser screenshots at 360px, 768px and 1440px.
- Keyboard-only walkthrough and screen-reader announcements.
- WCAG contrast measurements for every text and badge combination.
- Font loading: IBM Plex Sans Arabic and IBM Plex Sans are configured as preferred stacks but are not bundled yet.
- English LTR page-level behavior and light theme.

## Quality pillar 3 — Trustworthy building

**Positive**
- The page states that it is a preview and that indicators are disconnected.
- It does not present fabricated counts as live institutional data.
- Legal rules and module activation are described as approval-gated.
- Decorative topbar icons are not exposed as inert interactive controls.

**Production blockers**
1. Add authentication and server-enforced authorization before any institution or insured-person data is exposed.
2. Connect the dashboard to typed API responses and implement explicit loading, empty, error and permission-denied states.
3. Implement institution setup as a one-time authorized bootstrap operation.
4. Add browser-based responsive, keyboard and accessibility tests before production release.

## Performance review

- The dashboard is a Server Component and does not ship client-side state for static content.
- Route state is isolated to navigation components.
- No remote images, charting library, date library or other large client dependency is loaded.
- No client-side fetch waterfall exists yet because the screen is intentionally disconnected from API data.
- No performance improvement is claimed without a measured production build and browser baseline.

## Approval checklist

- [x] Product-specific institutional visual direction.
- [x] Arabic RTL document semantics.
- [x] Responsive navigation composition in source.
- [x] Shared shadcn/ui-compatible component primitives and semantic tokens.
- [x] Preview/disconnected state communicated.
- [ ] Real browser viewport and keyboard verification.
- [ ] Contrast and screen-reader audit.
- [ ] Authenticated API integration and real empty/error/loading states.
- [ ] Production approval.
