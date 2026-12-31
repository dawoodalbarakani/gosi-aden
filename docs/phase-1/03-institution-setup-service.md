# Institution Setup Service

**Status:** Application service and PostgreSQL store implemented; authenticated HTTP workflow pending.

## Invariants

- One institution profile is permitted for the installation.
- The database enforces a single installation row using a singleton key constrained to 1 and a unique index.
- A unique foreign-key index permits at most one institution profile per installation.
- An institution profile is created as a draft; it is not automatically approved or activated.
- A second create attempt returns a stable conflict diagnostic. The database constraint remains authoritative under concurrent requests.

## Validation

The application service validates:
- Required official name, country code, jurisdiction, default language and time zone.
- Two-letter uppercase country code format.
- Supported .NET culture tag.
- Recognized system time-zone identifier.
- Maximum official-name length.

The country and jurisdiction values are supplied by the institution. No Yemen-specific default or legal rule is inferred.

## Persistence behavior

The EF Core store opens a serializable transaction, checks for an existing profile, creates the singleton installation record when needed, and inserts the draft profile. PostgreSQL uniqueness and serialization conflicts are mapped to a typed institution-profile conflict.

## Security boundary

The setup service is registered for application use, but a public create endpoint is intentionally not exposed before Identity, authentication and authorization are implemented. The setup operation must later be restricted to a one-time bootstrap flow and an authorized institution administrator. No real institution record is created by this change.
