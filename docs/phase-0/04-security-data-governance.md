# Security, Privacy, and Data Governance Baseline

**Status:** Proposed control baseline; must be validated by institutional IT, security, legal, and records owners.

## 1. Data classification proposal

| Class | Examples | Handling principle |
|---|---|---|
| Public | Approved public service descriptions, office contact details | May be published after communications approval |
| Internal | Internal procedures, non-sensitive operational documentation | Staff access; no public repository by default |
| Confidential | Employer account details, non-public correspondence, internal financial reports | Need-to-know access, encryption, audit |
| Restricted personal / financial | Identity records, insured histories, wages, claims, pension files, bank/payment details | Strong access controls, approved hosting boundary, encryption, monitoring, retention controls |

Classification labels are a proposal. The institution must approve the official scheme.

## 2. Minimum security design

- Central identity provider and strong authentication; MFA for privileged and sensitive roles.
- Role-based access control plus data scope by branch, employer, case, and function where approved.
- Separation of duties for data entry, review, approval, posting, and payment authorization.
- Least privilege, time-bounded privileged access, periodic access reviews, and prompt revocation.
- Encryption in transit and at rest with managed key lifecycle.
- Secure secrets management; no credentials or tokens in Git, logs, screenshots, or issue trackers.
- Tamper-evident audit trail for authentication, access, record changes, legal rule changes, approvals, exports, and financial events.
- Input validation, rate limiting, secure session management, CSRF protections where relevant, and secure file upload scanning.
- Threat modeling and security testing against OWASP ASVS and applicable API security guidance.
- Centralized monitoring, alerting, incident response, and forensic preservation.
- Tested backups, point-in-time recovery where supported, offline/immutable backup copies, and documented disaster recovery.

## 3. Data integrity principles

- Never use floating-point types for currency or statutory calculations.
- Use database constraints, transactions, unique identifiers, idempotency keys, and concurrency control.
- Preserve source evidence and history for corrections to insured periods, wages, claims, and decisions.
- Do not silently overwrite approved decisions or historical legal-rule versions.
- Distinguish estimates from official decisions in both data model and user interface.
- Record the source, operator, reviewer, approver, timestamps, and reason for consequential changes.
- Restrict bulk export and require audit evidence for sensitive extracts.

## 4. Public repository safety

Allowed:
- Architecture documents, synthetic examples, generic schemas after security review, public source citations, and non-sensitive test fixtures.

Prohibited:
- Real insured-person or employer records, names, IDs, phone numbers, addresses, bank details, wage/pension data, case documents, access tokens, connection strings, internal network maps, and non-public legal or institutional documents.

Use synthetic, clearly labeled fixtures only. Add automated secret scanning and repository security checks before implementation work begins.

## 5. Hybrid deployment discovery

Before selecting cloud/on-prem placement, establish:
- Legal data residency and sovereignty constraints.
- Network connectivity and branch reliability.
- Institutional data-center capability and physical security.
- Cloud provider, region, processor agreements, subcontractors, and audit rights.
- Key ownership, backup location, replication, DR, and restore testing.
- Identity federation, secure connectivity, endpoint controls, and monitoring.
- Data classification for every service and integration.
- Exit strategy, data portability, and vendor lock-in controls.

No hosting architecture is approved by this document.
