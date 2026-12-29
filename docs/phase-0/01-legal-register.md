# Legal and Regulatory Register — Aden

**Status:** Preliminary research only — NOT a legal opinion or approval to encode rules.  
**Rule-engine status:** Blocked pending authenticated legal review.

## 1. Preliminary findings

The institution's Aden website states that its social-insurance framework was established under Law No. 26 of 1991, amended by Law No. 16 of 2008. It also describes a proposed 2013 law as having been returned to the legislature and not yet issued. The International Social Security Association (ISSA) country profile, with policies as of 1 January 2022, independently notes that Law No. 13 of 2013 is not applicable in Aden.

A different institution website presents Law No. 13 (referred to as 13 bis / 13 مكرر) of 2013 as its governing framework and publishes contribution and benefit descriptions. Those statements must not be generalized to the Aden institution.

The ISSA profile also lists a 2016 amendment in the regulatory framework table but does not identify its number or explain its territorial and subject-matter applicability in the cited extract. This is an additional unresolved legal item; the project must not assume whether it amended the Aden private-sector regime.

**Working legal baseline for discovery only:** Law No. 26 of 1991 as amended by Law No. 16 of 2008 is the strongest publicly visible starting point for Aden-specific verification. This is not a final determination of all currently applicable law. Certified official texts, the 2016 reference, subsequent amendments, implementing regulations, and institutional instructions must be obtained from authorized sources.

## 2. Source register

| ID | Source | What it supports | Reliability / limitation |
|---|---|---|---|
| LEG-001 | Aden institution — history and mandate: https://gcss-yemen.org/%D9%86%D8%B4%D8%A3%D8%A9-%D8%A7%D9%84%D9%85%D8%A4%D8%B3%D8%B3%D8%A9/ | Institution's public statement about Law 26/1991, Law 16/2008, 2013 proposal status, Aden headquarters, stated branches and functions | Primary institutional website; not a substitute for Gazette copies or a legal opinion |
| LEG-002 | ISSA Yemen country profile (policy snapshot 1 Jan 2022): https://www.issa.int/sites/default/files/documents/2024-01/Yemen%202022%20-%20ISSA%20country%20profile.pdf | Records Law 26/1991 amendments and expressly notes 2013 Law No. 13 is not applicable in Aden; also lists a 2016 amendment without identifying it in the cited table | Reputable comparative profile; dated snapshot, secondary source, not binding law |
| LEG-003 | Yemen Public Prosecution — Law No. 26/1991, Gazette issue 7/2 of 1991: https://www.agoye.gov.ye/page.php?id=314&lng=arabic | Publicly accessible text of the 1991 law | Government legal portal; verify against certified Gazette original and later amendments |
| LEG-004 | ILO NATLEX record for Law 26/1991: https://www.ilo.org/dyn/natlex/natlex4.detail?p_classcount=11&p_classification=15&p_count=89&p_country=YEM&p_isn=49356&p_lang=en | Metadata identifies Law 26/1991 and Law 16/2008 as an amending text dated 15 April 2008 | Metadata record; does not provide the complete Arabic consolidated text |
| LEG-005 | Other GOSI website — legislation: https://gcss.ye/Legislation/ | Publishes Law 13 bis of 2013 and related information | Different public institutional site; applicability to Aden is specifically disputed by LEG-001 and LEG-002 |
| LEG-006 | Yemen National Information Center — 2008 legislative announcement: https://www.yemen-nic.info/news/detail.php?ID=17147 | Reports issuance of Law No. 16 of 2008 amending Law No. 26 of 1991 | Government information portal; announcement is not the full amendment text |

## 3. Unresolved legal questions — blocking items

- Obtain certified Gazette copy of Law No. 26 of 1991, including issue, publication date, and all schedules.
- Obtain certified full text of Law No. 16 of 2008 amending Law No. 26 of 1991; identify every amended, repealed, and transitional article.
- Identify the 2016 amendment cited by ISSA: instrument number, title, publication, scope, territorial applicability, and effect on Aden.
- Obtain the executive regulation for Law No. 26/1991 and every amendment or replacement.
- Confirm whether any subsequent presidential, governmental, ministerial, board, or institutional decisions apply in Aden after 2008.
- Confirm the exact legal status of the 2013 instrument in Aden and obtain the official return / non-promulgation evidence if relied upon.
- Obtain binding circulars, board resolutions, administrative instructions, court judgments, and legal interpretations that affect operations.
- Confirm applicable labor, tax, public finance, electronic transactions, cybercrime, evidence, privacy, archives, procurement, and records-retention laws.
- Identify applicable rules for foreign workers, Yemeni workers abroad, voluntary insurance, self-employed persons, and special categories.
- Validate all contribution rates, contribution bases, ceilings/floors, penalties, deadlines, benefit formulas, minimums/maximums, eligibility conditions, and survivor allocations against the consolidated legal baseline.
- Confirm legal treatment of historical periods, interrupted service, wage corrections, retroactivity, refunds, debt settlements, and appeal deadlines.

## 4. Rule governance required before implementation

Each rule must be represented as a versioned legal rule record with at least:
- Rule identifier and domain.
- Exact source instrument, article, paragraph, and Gazette reference.
- Effective-from and effective-to dates.
- Applicable population, jurisdiction, and insurance branch.
- Approved interpretation and worked examples.
- Legal reviewer, actuarial/finance reviewer where relevant, approver, and approval timestamp.
- Test cases demonstrating expected results and edge cases.
- Supersession relationship and migration/recalculation policy.

The system must retain the rule version and input evidence used for every assessment or benefit decision. Recalculation must not silently overwrite an earlier approved decision.

## 5. Prohibited implementation shortcuts

- Do not hard-code rates copied from websites.
- Do not treat Law No. 13 of 2013 as applicable in Aden without a written legal determination.
- Do not assume the 2016 amendment's number or applicability from the ISSA summary.
- Do not infer missing provisions from the 1991 text alone.
- Do not use current website calculators as a legal source of truth.
- Do not let administrators edit legal formulas without an authorized, auditable approval workflow.
- Do not recalculate historical entitlements under a new rule without an explicit legal and operational decision.

## 6. Legal gate

**Gate owner:** Institution's authorized legal affairs function.  
**Required evidence:** Certified instruments and written legal applicability matrix.  
**Exit condition:** Signed legal baseline with all unresolved items explicitly accepted, excluded, or assigned. Until then, legal calculation modules remain design-only.
