# Bill Management System

ASP.NET Web Forms application for utility bills and Officers' Bar operations.
Both modules reuse the existing shared user accounts and page permissions.

| Connection | Database | Purpose |
| --- | --- | --- |
| `CGDash` | `User_DB` | Existing users, login and permissions |
| `BillManagement` | `BillManagementDB` | Bill records and audit history |
| `OfficersBar` | `OfficersBarDB` | Existing Bar operations |
| `CGHRMS` | `SLCG_HRMS` | Personnel lookup |

`CG_Dashboard/Web.config` loads an untracked `ConnectionStrings.config` from the
same directory. Copy `ConnectionStrings.example.config` to that filename and
provide approved credentials locally. Never commit the real connection file.
Billing uses the restricted `BillManagementApp` account; it does not use the
shared identity connection as a fallback. Bill page requests do not create schema.

Build with Visual Studio 2022/MSBuild and the .NET Framework 4.7.2 targeting pack.
Restore the solution's NuGet packages before the first build. IIS Express can run
the `CG_Dashboard` application directory for local testing.

Deployment instructions are in [DEPLOYMENT.txt](DEPLOYMENT.txt). SQL migrations
under `CG_Dashboard_SQL` are additive; existing accounts and business data are
preserved. Existing local test bills are not migrated to the production database.

Run the database and authenticated HTTP checks with:

```powershell
.\tests\bill-database.ps1
.\tests\bill-http.ps1 -BaseUrl http://localhost:13067
```

`scripts/Build-BillRelease.ps1` creates a release without credentials.
`scripts/Build-UsbRelease.ps1` explicitly bundles the private connection file for
trusted offline transfer. Both write to the ignored `artifacts` directory. The
private USB ZIP is a local deployment artifact and must never be committed.
