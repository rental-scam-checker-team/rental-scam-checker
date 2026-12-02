# Test log: Login and API lock (tblAdmin, RSC-15 and RSC-54)

Owner: Ambika Pandey · Jira: RSC-15, RSC-54 · Test files: `AdminTests.cs`, `AdminTokenTests.cs`, `ApiLockTests.cs`

**Result:** all automated login and lock tests passed in `dotnet test` (272 passed in the whole run; the only 12 failures were the risk check database tests, which need the risk check SQL script run on the local database).

Manual tests (sections 4 and 5): fill in the actual result after you run them.

## 1. Unit tests: password hashing (Admin)

| ID | Test | Input | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- | --- |
| L01 | Hash is not the plain password | "Secret123!" | Hash does not contain the password | As expected | Pass |
| L02 | Same password, different hashes | "Secret123!" twice | Two different hashes (random salt) | As expected | Pass |
| L03 | Correct password | "Secret123!" | Accepted | Accepted | Pass |
| L04 | Wrong password | "Wrong123!" | Refused | Refused | Pass |
| L05 | Capital letters matter | "secret123!" | Refused | Refused | Pass |
| L06 | Blank password | "" | Refused | Refused | Pass |
| L07 | Broken stored hash | "not-a-hash" | Refused, no crash | Refused | Pass |
| L08 | Test admin from the SQL script | "Admin123!" | Accepted | Accepted | Pass |
| L09 | Test admin, wrong password | "admin123" | Refused | Refused | Pass |

## 2. Unit tests: login tokens (AdminTokens)

| ID | Test | Input | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- | --- |
| K01 | New token works | token from Issue() | Valid | Valid | Pass |
| K02 | Each login gets its own token | two logins | Two different tokens | As expected | Pass |
| K03 | Token is long and random | new token | 64 characters | 64 characters | Pass |
| K04 | No token | null | Refused | Refused | Pass |
| K05 | Blank token | "" | Refused | Refused | Pass |
| K06 | Spaces only | "   " | Refused | Refused | Pass |
| K07 | Made-up token | "made-up-token" | Refused | Refused | Pass |
| K08 | Just before 8 hours | login + 7:59:59 | Valid | Valid | Pass |
| K09 | At 8 hours | login + 8:00:00 | Refused (expired) | Refused | Pass |
| K10 | After logout | removed token | Refused | Refused | Pass |
| K11 | One admin logs out | two tokens, remove the first | Second still valid | Valid | Pass |

## 3. Unit tests: which requests need a login (ApiLock)

| ID | Request | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| A01–A05 | GET on listings, risk checks (incl. report and price check), price benchmarks, safety tips | Open, no login needed | Open | Pass |
| A06 | OPTIONS /api/safetytips (browser CORS check) | Open | Open | Pass |
| A07–A08 | POST /api/auth/login (also lower case and trailing /) | Open | Open | Pass |
| A09 | POST to a page outside /api (Swagger) | Open | Open | Pass |
| A10–A21 | POST, PUT and DELETE on listings, risk checks, price benchmarks, safety tips (12 requests) | Login needed | Login needed | Pass |
| A22 | delete on /API/SafetyTips/1 (different capitals) | Login needed | Login needed | Pass |
| A23 | PATCH /api/safetytips/1 | Login needed | Login needed | Pass |
| A24 | POST /api/auth/logout | Login needed | Login needed | Pass |
| A25 | Header "Bearer ABC123" | Token ABC123 | ABC123 | Pass |
| A26–A30 | No header, "", "Bearer ", "Basic ABC123", "ABC123" | No token | No token | Pass |

## 4. API tests (Swagger, http://localhost:5024/swagger)

| ID | Request | Input | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- | --- |
| S01 | POST /api/auth/login | admin / Admin123! | 200 with adminId, username and token | | |
| S02 | POST /api/auth/login | admin / wrong | 401 "Wrong username or password." | | |
| S03 | POST /api/safetytips, not authorized | valid tip | 401 "Please log in first." | | |
| S04 | PUT /api/safetytips/{id}, not authorized | existing id | 401 | | |
| S05 | DELETE /api/listings/{id}, not authorized | existing id | 401, listing still there | | |
| S06 | GET /api/safetytips, not authorized | none | 200, all tips | | |
| S07 | GET /api/riskchecks/{id}, not authorized | existing id | 200 (report still loads) | | |
| S08 | Authorize with the token, then POST /api/safetytips | valid tip | 201, tip added | | |
| S09 | Authorized, DELETE /api/safetytips/{id} | the new tip | 204 | | |
| S10 | POST /api/auth/logout, then POST /api/safetytips with the same token | valid tip | 204, then 401 | | |

## 5. Page tests (http://localhost:5173)

| ID | Action | Expected result | Actual result | Pass/Fail |
| --- | --- | --- | --- | --- |
| P01 | Open /safetytips without logging in | Sent to the login page | | |
| P02 | Log in with a wrong password | "Wrong username or password." | | |
| P03 | Log in as admin | Risk checks page, name and Log out in the top bar | | |
| P04 | Add a safety tip | "Tip added." | | |
| P05 | Edit and delete that tip | "Tip updated." then "Tip deleted." | | |
| P06 | Add a listing and a price benchmark | Saved as before | | |
| P07 | Restart the API, then try to add a tip | Sent back to the login page (old token gone) | | |
| P08 | Log out | Back on the login page, menu hidden | | |
