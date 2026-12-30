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
