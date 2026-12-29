# Web application

Arabic RTL administration interface for the Universal Social Insurance Management System.

## Stack

- Next.js App Router and React
- TypeScript
- Tailwind CSS v4
- shadcn/ui-compatible primitives and design tokens
- Lucide icons

## Local development

Run from this directory:

    npm install
    npm run dev

Validation:

    npm run lint
    npm run typecheck
    npm run build

## Design direction

- Institutional dark navy surfaces with restrained teal actions.
- Arabic-first RTL composition with English-ready metadata.
- Responsive right-side desktop navigation and fixed mobile bottom navigation.
- Keyboard-visible focus, skip link, semantic page sections and accessible navigation labels.
- Dashboard is labelled as a preview and does not fabricate live institutional data.

## Current boundary

This interface is not yet connected to the API. Secondary sections are route placeholders and clearly state that their operational workflows are not implemented. No authentication or production user data is present.
