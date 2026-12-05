# SLCG page permissions: implementation and verification

## Policy

`CG_Dashboard/SharedServices/AccessControlService.cs` is the policy source for all 95 root Web Forms pages. `Global.asax.cs` checks each ASPX request before its handler runs, including pages without `Site1.Master`. It redirects missing sessions to `UserLogin.aspx` and denied requests to `AccessDenied.aspx`. The master page uses the same service for menu visibility. `BaseSecurePage.cs` is available for new pages; existing pages are covered by the global hook.

The baseline has exactly these public authenticated grants:

| Access | Actions | Pages |
| --- | --- | --- |
| Yes | No | Admin_Meeting, CG_Generals, DG_Memorandum |
| Yes | Yes | PersonalProfile, PersonnelDetails, Service, SLCG_PersonalRegister, ConferenceEnrollmentReport, CourseEnrollmentReport, CreateUniformRequest, MyUniformRequests, UniformHistory, ViewUniformRequest, UserLogin, UserSignup |
| No | No | Every other ASPX page unless an explicit user grant exists |

Home, login/signup and AccessDenied remain reachable as operational entry and error pages. Home postbacks remain enabled for its report calendar. The baseline does not create or overwrite database rows. `UserPagePermissions` rows entered in `Permission_Management.aspx` override the baseline, with Allow Actions ignored when Allow Access is false. Admin and Super Admin roles in `Member_Sign_Up`, plus the protected NRT 3354 / NIC 882403211V account, receive full effective rights while active. Permissions are cached in session for 15 seconds, so changes become visible in an existing session within that period.

Bar URLs with `?bar=Officers` and `?bar=SeniorSailors` are separate keys. Other query parameters do not create new permission keys. URL normalization handles case, URL encoding and whitespace before `.aspx`.

For read-only pages, the global request hook blocks action postbacks before page handlers. At render time, the service marks action controls with `data-action="true"` and hides them, including GridView command columns and controls on standalone pages. Search, filtering, paging and navigation remain available. Existing SQL-backed business handlers and control IDs remain in place. The global session-bound ViewState key was removed after it caused a MAC validation failure on a Home.aspx postback; the application's existing ViewState MAC and event validation configuration remains in effect.

## Member and permission management

The normal `Member_Management.aspx` and `Permission_Management.aspx` pages default to No/No. The IT Technology menu has a separate `Member_Management.aspx?quick=activate` link for the specific general-user Activate Account exception. That route renders only the member lookup and activation controls; its POST targets are restricted. Activation checks `SLCG_HRMS.dbo.SLCG_Person.AVAILABILITY` by NIC or official number and fails closed if availability cannot be verified. OUT OF STATION disables the button and is also checked by the server handler. Full Member Management protects NRT 3354 / NIC 882403211V from role changes, suspension, deactivation and deletion in both UI and handlers. Its header displays the effective Super Admin designation without changing Session variables.

`Permission_Management.aspx` shows baseline values for users without explicit rows and saves per-user overrides to `UserPagePermissions` in a transaction. It rejects Allow Actions without Allow Access in the server handler and in the UI. No permission schema change was needed. Existing session fields and logout controls are retained.

The existing `css/slcg-theme.css` supplies the shared navy theme. `css/home-dashboard.css` displays the complete local `imgs/banner.png` with `object-fit: contain` and keeps the image visible on narrow screens. The supplied name `banner (1).png` does not exist in the project; `imgs/banner.png` is the existing banner resource.

## Verification performed

- MSBuild Debug: passed.
- Full source site smoke test: Home, Member Management, Permission Management and all seven equipment pages rendered without CS0433 or ASPX compilation errors; session header remained visible.
- Non-admin full site test: baseline read-only page rendered; Search remained available; Save and generic action LinkButton were hidden; forged Save and LinkButton postbacks did not execute. The real Admin Meeting page retained logout and navigation.
- Non-admin full site test: Authorized Records and normal Member Management redirected to AccessDenied; the quick activation route rendered without administrator controls. Lookup of an OUT OF STATION member disabled activation.
- Admin full site test: role override allowed a normally restricted page and action button. Protected member role, suspend, deactivate and delete controls rendered disabled.
- Real Home.aspx GET and POST with rendered ViewState: passed MAC validation and retained the complete banner after removal of the global session-bound key.
- Isolated `CG_Dashboard_EquipmentQA` test: explicit read-only grant, full grant, revocation, baseline override, invalid Access=No/Actions=Yes combination and independent Officers/Senior Sailors bar keys passed. Test permission rows were removed; a follow-up query found zero remaining `RBAC_QA_TEST_%` rows. The temporary staging directory was also removed.

## Remaining verification

The live Permission Management checkbox save flow was reviewed in code but was not submitted against production. A browser walkthrough of every one of the 95 legacy pages, all CRUD paths and responsive breakpoints remains necessary before a production rollout. The centralized request hook covers those pages, but the smoke tests exercised representative pages and the equipment module rather than every legacy handler. No production database schema or operational records were changed for this RBAC work.
