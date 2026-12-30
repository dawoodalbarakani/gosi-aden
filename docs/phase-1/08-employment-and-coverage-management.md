# Employment and Coverage Management

## Purpose
Record effective-dated employment relationships between an insured person and an employer while preserving the complete service history when a person moves between employers.

## Domain model
Each relationship is a distinct record with insured person and employer references, inclusive start and optional end date, optional institution-configured job classification and work-location codes, lifecycle-controlled coverage status, creation timestamp and optimistic version.

A move to another employer creates a new relationship. It does not overwrite or delete the previous relationship.

## Temporal overlap policy
The core deliberately does not impose a universal no-overlap database constraint. Concurrent employment can be legitimate in some jurisdictions or schemes. The current slice detects and returns overlapping periods as a review signal. A future institution configuration package must define the applicable policy (allow, warn, require approval, or reject), its effective dates, and any exceptions before automatic enforcement is enabled.

## API
GET /api/v1/employments?insuredPersonId=&page=&pageSize= — permission employment.read.
POST /api/v1/employments — permission employment.create.

New relationships start as pending_review. Clients cannot set coverage status. Invalid date ranges are rejected. Missing person/employer references are rejected safely.

## Security and readiness
This module references sensitive insured-person records. Use synthetic data only. Field-level authorization, transactionally coupled audit events, purpose limitation, retention, encryption/key management, and organization-scope filtering remain production gates. The module does not calculate contributions, eligibility, benefits, or make financial postings.
