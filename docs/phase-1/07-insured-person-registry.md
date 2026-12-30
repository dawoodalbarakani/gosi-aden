# Insured Person Registry — vertical slice
## Scope
The registry creates a jurisdiction-neutral identity record for an insured person. It is a person registry, not a contribution, eligibility, pension or benefits engine. It is not a household, employer or employment relationship model.
## Data model
- `insured_person`: internal person number, names, optional date of birth and configured sex code, country and jurisdiction, lifecycle state, optimistic version, timestamps.
- `insured_identifier`: one or more external identifiers, namespaced by issuing country and identifier type. Values are stored exactly as supplied after whitespace trimming; the database enforces uniqueness in that namespace.
- A person number is unique per installation. An optional partial unique index permits at most one primary identifier per person.
- No national identifier type, sex-code vocabulary, age threshold, contribution or legal eligibility is hardcoded. These are future approved institution configuration.
## API
- `GET /api/v1/insured?search=&page=&pageSize=` requires `insured.read`.
- `GET /api/v1/insured/{id}` requires `insured.read`.
- `POST /api/v1/insured` requires `insured.create`; status is always `pending_review`.
- Pagination is bounded to 1–100 rows and deterministic ordering.
## Privacy and release boundaries
The registry contains personal data. Only synthetic records are permitted in development and CI. Production requires field-level access policy, purpose limitation, data retention/deletion rules, encryption/key management, access logging, audit-in-transaction, data-subject rights, backup/restore controls and independent security review. The current list endpoint does not yet implement branch/organizational data-scope filtering. It must not be exposed to production users until those controls are approved and implemented.
