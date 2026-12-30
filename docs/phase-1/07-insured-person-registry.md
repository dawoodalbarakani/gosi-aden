# Insured Person Registry — vertical slice
## Scope
The registry creates a jurisdiction-neutral identity record for an insured person. It is a person registry, not a contribution, eligibility, pension or benefits engine. It is not a household, employer or employment relationship model.
## Data model
- `insured_person`: owning organization unit (required for new registrations), internal person number, names, optional date of birth and configured sex code, country and jurisdiction, lifecycle state, optimistic version, timestamps.
- `insured_identifier`: one or more external identifiers, namespaced by issuing country and identifier type. Values are stored exactly as supplied after whitespace trimming; the database enforces uniqueness in that namespace.
- A person number is unique per installation. An optional partial unique index permits at most one primary identifier per person.
- No national identifier type, sex-code vocabulary, age threshold, contribution or legal eligibility is hardcoded. These are future approved institution configuration.
## API
- `GET /api/v1/insured?search=&page=&pageSize=` requires `insured.read`.
- `GET /api/v1/insured/{id}` requires `insured.read`.
- `POST /api/v1/insured` requires `insured.create`, an owning organization unit inside the caller's scope and an active effective-dated unit; status is always `pending_review`.
- Pagination is bounded to 1–100 rows and deterministic ordering.
## Privacy and release boundaries
The registry contains personal data. Only synthetic records are permitted in development and CI. Production requires field-level access policy, purpose limitation, data retention/deletion rules, encryption/key management, access logging, audit-in-transaction, data-subject rights, backup/restore controls and independent security review. Employer and insured-person list/detail queries now apply organization-closure predicates using typed local scope grants; records with null ownership are excluded. Employment queries additionally require access to the owning units of the employment relationship, insured person and employer. This is a first row-scope control, not a complete production privacy program: field-level access policy, purpose limitation, retention/deletion rules, encryption/key management, access logging, audit-in-transaction, data-subject rights, backup/restore controls and independent security review remain mandatory.
