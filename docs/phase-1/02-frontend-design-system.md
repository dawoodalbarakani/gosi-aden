# Web Design System — Initial Direction

**Status:** Implemented as a frontend foundation; formal design review and browser verification pending.

## Product intent

A high-trust administrative workspace for a social-insurance institution. Each deployment serves one institution. The interface must support complex configuration and governance without looking like a consumer banking app or a generic analytics template.

## Visual language

- **Deep ink:** #0B1218 — application canvas.
- **Institutional navy:** #0E1820 — navigation and structural surfaces.
- **Panel slate:** #111D25 — content surfaces.
- **Signal teal:** #45C6B0 — primary actions and active navigation.
- **Muted steel:** #91A4AD — secondary text.
- **Divider slate:** #263640 — borders and separators.
- Typography: bundled IBM Plex Sans Arabic Variable first, IBM Plex Sans Variable second, with system sans-serif fallback. Both variable font families are loaded locally through Fontsource; no runtime Google Fonts request is required.
- Default appearance: dark. Tokens are semantic CSS variables to permit a future light theme without rewriting components.

## Layout system

- Desktop: persistent 18rem right-side navigation, 4-column summary grid at wide breakpoints, content max-width 100rem.
- Tablet: fluid content grid and compact spacing.
- Mobile: no desktop sidebar; bottom navigation respects device safe-area insets; content receives bottom clearance.
- Direction: root document is Arabic RTL; individual future English content may opt into LTR at component boundaries.

## Component foundation

- Button variants: primary, secondary, outline and ghost.
- Card primitives: Card, CardHeader, CardTitle, CardDescription and CardContent.
- Badge variants: neutral, info, success and warning.
- Separator and utility class merger.
- shadcn/ui configuration is present for future CLI-managed component additions.

## Trust and accessibility rules

- Preview data is visibly labelled as disconnected and illustrative.
- No operational KPI or institutional record is represented as live data.
- Primary actions should navigate to an implemented workflow; unfinished sections disclose their status.
- Keyboard focus is visible and a skip link is provided.
- Status is not communicated by color alone; each badge has text.
- Interactive controls require a real action; decorative status indicators are not presented as buttons.

## Initial review notes

- Verified from source: root RTL direction, responsive desktop/mobile navigation, skip link, focus-visible styling, preview disclaimer and no fabricated operational counts.
- Not yet verified: real-device screenshots, keyboard walkthrough in a browser, contrast measurement, screen-reader testing, light theme, or connected API states. CI production build is the first font asset integration check.
- Next design review: test 360px mobile, 768px tablet and 1440px desktop; inspect all navigation states and loading/empty/error states once API integration exists.
