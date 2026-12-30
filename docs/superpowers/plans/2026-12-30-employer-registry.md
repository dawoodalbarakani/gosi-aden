# Employer Registry Implementation Plan

## Scope
Deliver the first employer master-data vertical slice across abstractions, application validation, PostgreSQL persistence, API authorization/contracts, tests and a frontend registry surface. Keep all work on the existing PR branch.

## Ordered implementation
1. Contracts and validation
   - Add employer draft, identifier draft, summary, paged-list and registration-result contracts.
   - Add IEmployerRegistryStore abstraction.
   - Add EmployerRegistrationService with bounded validation and duplicate-conflict mapping.
   - Add unit tests for required fields, lengths, code normalization, identifier normalization and invalid payloads.
2. Persistence
   - Add employer and identifier EF entities and explicit model configuration.
   - Add PostgreSQL migration and update the model snapshot.
   - Enforce unique employer number, unique identifier namespace/value and one primary identifier per employer.
   - Add migration integration coverage using the CI PostgreSQL service.
3. API
   - Register the EF store only when Platform PostgreSQL is configured.
   - Add list/detail/create endpoints with explicit DTOs, pagination limits and employers.read / employers.create policies.
   - Never accept lifecycle status from the client.
   - Add HTTP tests for anonymous denial, invalid requests and OpenAPI contract exposure.
4. Frontend
   - Replace the /employers placeholder with an Arabic RTL directory experience.
   - Include search, status filtering, pagination, details and a create-form interaction boundary.
   - Keep demo fixtures unmistakably labelled; never present fixtures as live API data.
   - Preserve loading, empty, unauthorized, unavailable and error states.
5. Verification and handoff
   - Run .NET build/tests and web lint/typecheck/build via CI.
   - Inspect failures and correct them before reporting completion.
   - Update PR description/comment with changed scope and actual CI result.
   - Do not merge or deploy.

## Risks and controls
- Employer registration rules differ by jurisdiction: keep identifiers configurable and avoid country-specific validation.
- Public DTO drift: map explicitly; never serialize EF entities.
- Unauthorized data exposure: permission policies on every route and bounded query projection.
- Migration risk: additive migration only; do not apply to production.
- Frontend/API authentication is not yet integrated end-to-end; show an explicit authentication/unavailable state rather than bypassing API security.