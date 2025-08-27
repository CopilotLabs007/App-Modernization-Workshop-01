# .NET 8 Upgrade Report

## Project target framework modifications

| Project name                                   | Old Target Framework | New Target Framework | Commits                                    |
|:-----------------------------------------------|:--------------------:|:--------------------:|--------------------------------------------|
| MVC5_Testing_1\MVC5_Testing_1.csproj           | net48                | net8.0               | 664f332e, 494c8ea7, f923a57e               |
| ControllerTest\ControllerTest.csproj           | net48                | net8.0               | 7a625431, d0916004, 18ccc639, f923a57e     |

## NuGet Packages

| Package Name                          | Old Version | New Version | Commit Id  |
|:--------------------------------------|:-----------:|:-----------:|-----------|
| bootstrap                             | 3.0.0       | 5.3.8       | 494c8ea7  |
| EntityFramework (MVC5_Testing_1)      | 6.1.1       | 6.5.1       | 6a9829f0  |
| EntityFramework (ControllerTest)      | 6.1.2       | 6.5.1       | d0916004  |
| jQuery                                | 1.10.2      | 3.7.1       | 494c8ea7  |
| jQuery.Validation                     | 1.11.1      | 1.21.0      | 494c8ea7  |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.2     | 4.0.0       | 494c8ea7  |
| Moq                                   | 4.2.1502.0911 | 4.20.72    | d0916004  |
| NUnit                                 | 3.0.0-alpha-5 | 4.4.0     | d0916004  |
| Unity                                 | 3.0.1304.1  | 5.11.10     | 6a9829f0  |
| Unity.Mvc5                            | 1.1         | (removed)   | 664f332e  |
| Microsoft.AspNetCore.SystemWebAdapters (MVC5_Testing_1) | (added) | 2.0.0 | 6a9829f0 |
| Microsoft.AspNetCore.SystemWebAdapters (ControllerTest) | (added) | 2.0.0 | d0916004 |
| System.Configuration.ConfigurationManager | (added) | 9.0.8 | 6a9829f0 |

## Project feature upgrades

### MVC5_Testing_1

- Global.asax application startup (Application_Start) migrated to Program.cs minimal hosting model.
- Unity + Unity.Mvc5 DI replaced with built-in dependency injection; Unity.Mvc5 package removed.
- Conventional routing (RouteConfig) replaced with endpoint routing via MapControllerRoute.
- Removed legacy ASP.NET MVC5 configuration files and unused assembly references.
- Upgraded EntityFramework and front-end libraries (jQuery, Bootstrap, jQuery.Validation, Microsoft.jQuery.Unobtrusive.Validation) to secure versions.

### ControllerTest

- Migrated to SDK-style .NET 8 test project structure.
- Upgraded EntityFramework, Moq, NUnit to supported versions.
- Removed legacy system assembly references and obsolete packages.config.
- Updated references to ASP.NET Core MVC types.

## All commits

| Commit ID  | Description                                                 |
|:-----------|:------------------------------------------------------------|
| f923a57e   | Commit upgrade plan                                         |
| 664f332e   | Migrated project from ASP.NET MVC5 to ASP.NET Core           |
| 494c8ea7   | Upgrade MVC5_Testing_1 project to .NET 8 SDK style           |
| 6a9829f0   | Update project dependencies and EDMX model path              |
| 7a625431   | Modernize ControllerTest project to SDK-style and .NET 8     |
| d0916004   | Update ControllerTest.csproj dependencies and versions       |
| 18ccc639   | Update project metadata and migrate to ASP.NET Core MVC      |

## Next steps

- Run full build and add/adjust unit or integration tests (none detected automatically).
- Review web.config migration needs (environment config -> appsettings.json) if not fully addressed.
- Evaluate removal of SystemWebAdapters if not required by remaining code paths.
- Consider migrating EF6 to EF Core if long-term modernization desired.

