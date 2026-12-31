# Configurable Workflow and Approval Engine

**Status:** Proposed product specification  
**Scope:** Reusable workflow infrastructure for one institution per installation

## 1. Purpose

Allow each institution to configure administrative processes without creating a custom source-code fork for every procedure. The engine models case lifecycles, tasks, routing, approvals, delegations, service targets, notifications and evidence requirements. It does not decide legal policy; it executes workflows under approved configuration and module authorization.

## 2. Workflow definition

A versioned workflow definition includes:
- Workflow ID, name, module, purpose and schema version.
- Trigger and permitted initiating channels.
- Typed input schema and required evidence.
- States and terminal states.
- Transitions with guards and required actions.
- Assignment rules: role, organizational unit, branch scope, workload or named queue.
- Approval steps, quorum/sequence and separation-of-duties constraints.
- Delegation rules and delegation validity dates.
- Service targets, calendars, pause conditions and escalation.
- Notifications and document templates.
- Cancellation, withdrawal, rejection, return-for-correction and appeal paths.
- Audit events and retention class.
- Effective dates and activation approvals.

## 3. Runtime model

Each workflow instance records:
- Workflow definition ID and immutable version.
- Business record reference and module owner.
- Current state and state-entry timestamp.
- Tasks, assignees, decisions and delegation evidence.
- Input snapshot and evidence/document references.
- Transition history with actor, authority, timestamp and reason.
- SLA clock events, pauses and escalations.
- Correlation/idempotency keys for external triggers.

A workflow transition is a server-side command. The client cannot directly set the state field.

## 4. Authorization and separation of duties

- A transition requires both module permission and organizational data scope.
- Approval authority is resolved from the institution's approved role/delegation matrix.
- The initiator cannot approve their own action when the configured control requires maker-checker separation.
- A delegated approver must have a valid, scoped, time-bounded delegation.
- High-risk decisions may require sequential or quorum approval.
- Workflow configuration cannot grant a permission the identity/access module has not assigned.
- Every denial and override attempt is audited.
- Emergency override requires a configured authority, reason, evidence and retrospective review.

## 5. Safe configuration model

Workflow definitions are declarative and schema-validated. Guards use the same constrained expression model as the legal rules engine, limited to declared workflow facts and approved domain functions. No arbitrary scripts, SQL, network calls or shell execution are allowed.

A workflow designer should support:
- State/transition canvas and tabular editing.
- Role and branch assignment configuration.
- Evidence/document requirements.
- Approval sequence and quorum.
- SLA calendars, pause rules and escalations.
- Preview/simulation with synthetic cases.
- Version diff, validation and approval.
- Effective-dated activation and rollback by new version.

## 6. Workflow lifecycle

**Draft → Validated → Simulated → Reviewed → Approved → Scheduled → Active → Superseded → Archived**

An active definition is immutable. Changing an active workflow creates a new version. Existing instances remain pinned to their original version unless an explicit, authorized migration policy moves eligible in-flight instances. Such migration must produce a before/after impact report and audit record.

## 7. Example generic process templates

These are neutral templates, not assertions about any country's legal procedure:
- Employer registration and profile change.
- Insured-person enrollment and employment update.
- Monthly declaration review and contribution assessment.
- Payment allocation and bank reconciliation exception.
- Pension/benefit claim intake and evidence review.
- Employer inspection and corrective-action follow-up.
- Objection/appeal intake and independent review.
- Certificate request and controlled issuance.

Each template is a starting point only. Required steps, authorities, deadlines and evidence are institution-configured.

## 8. Reliability requirements

- Transitions use optimistic concurrency/version checks.
- External triggers and scheduled jobs are idempotent.
- Notifications are emitted through an outbox after transaction commit.
- Retry policies cannot duplicate approvals, postings or state transitions.
- SLA calculations use the configured calendar and time zone pinned to the workflow version.
- Workflow events are retained as append-only history.
- Long-running cases support resumable tasks and exception queues.

## 9. Acceptance criteria

- [ ] Workflow definitions are versioned, effective-dated and immutable after activation.
- [ ] Every transition is authorized server-side and audited.
- [ ] Branch/organizational scopes are enforced independently of UI visibility.
- [ ] Maker-checker and delegated approval constraints are configurable and testable.
- [ ] Invalid state graphs, unreachable terminal states and missing approval authority are rejected.
- [ ] Active workflow changes do not silently alter in-flight cases.
- [ ] Notifications use a transactional outbox and idempotent delivery.
- [ ] SLA clocks honor configured calendars, time zones and pause conditions.
- [ ] Administrators cannot execute arbitrary code through workflow configuration.
