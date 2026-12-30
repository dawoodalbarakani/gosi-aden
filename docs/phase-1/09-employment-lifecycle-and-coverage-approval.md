# Employment Lifecycle and Coverage Approval

## Controlled transitions
New employment relationships start in pending_review. The lifecycle API supports:
- pending_review -> active (approve)
- active -> suspended (suspend)
- suspended -> active (reactivate)
- active/suspended -> ended (end)

All transitions require employment.manage and an expected version. The version is incremented atomically; stale versions return a conflict and must be reloaded. Invalid transitions are rejected.

## End of service
Ending a relationship requires an end date on or after its start date and not beyond an already recorded end date. The prior relationship remains in the database. Re-employment is recorded as a new relationship; history is not overwritten.

## API
POST /api/v1/employments/{id}/lifecycle
Body: action, expectedVersion, optional endDate, reasonCode and notes.
Actions: approve, suspend, reactivate, end.

The client cannot directly set an arbitrary coverage status. The endpoint is a controlled state machine.

## Governance
Reason codes and notes are accepted by the command contract but are not yet persisted as an immutable lifecycle event. A dedicated transactionally coupled audit/event ledger is required before operational approval or service termination. Use synthetic data only until audit, field-level access, scope filtering, retention and encryption gates are closed.


## Employment audit and separation-of-duties extension

The lifecycle transition now writes an immutable application-level event ledger in the same EF Core SaveChanges transaction as the employment status/version update. Each event records the relationship, action, previous and resulting status, optional end date, verified local actor ID, UTC occurrence time, reason code, notes, correlation ID and resulting version. A unique relationship/version index prevents duplicate event versions.

Registration records the creator's local user ID and writes the initial `registered` event in the same persistence transaction. Lifecycle actor identity is read only from the locally resolved `local_user_id` claim; clients cannot nominate an actor. Approval is rejected when the approver is the registering user. A pending relationship may also be rejected, but rejection requires a reason code and is captured as a distinct lifecycle event. Records created before creator attribution was introduced have a null creator and are deliberately blocked from automatic approval until an authorized, documented remediation establishes their origin.

The EF context rejects update/delete operations against lifecycle events. This is an application guard only: database-owner-proof immutability, signed/hash-chained evidence, privileged DBA access monitoring, retention policy and external audit export remain production hardening requirements. The event actor ID is stored as a UUID without a cross-database foreign key because platform and identity stores are separate databases.

The frontend does not yet expose approval buttons. The current Next.js same-origin proxy requires a bearer token supplied by an authenticated caller, while frontend OIDC sign-in/token acquisition is not yet implemented. Showing apparently actionable approval controls before that integration would be misleading and unsafe. The review UI is deferred until the frontend identity session and scoped API access are implemented.

Synthetic data only. Do not use for live coverage approval until institution-specific delegation, scope filtering, policy configuration, operational monitoring and security review are approved.
