# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that an .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade MVC5_Testing_1.csproj
4. Upgrade ControllerTest.csproj
5. Run unit tests to validate upgrade in the projects listed below:
  (no test projects discovered)

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

Table below contains projects that do belong to the dependency graph for selected projects and should not be included in the upgrade.

| Project name                                   | Description                 |
|:-----------------------------------------------|:---------------------------:|
| (none)                                         |                             |

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                         | Current Version          | New Version | Description                                      |
|:-------------------------------------|:------------------------:|:-----------:|:-------------------------------------------------|
| bootstrap                            | 3.0.0                    | 5.3.8      | Security vulnerability                           |
| EntityFramework                      | 6.1.1;6.1.2              | 6.5.1      | Deprecated; recommended newer version            |
| jQuery                               | 1.10.2                   | 3.7.1      | Security vulnerability                           |
| jQuery.Validation                    | 1.11.1                   | 1.21.0     | Security vulnerability                           |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.2                 | 4.0.0      | Deprecated package                               |
| Moq                                  | 4.2.1502.0911            | 4.20.72    | Incompatible with .NET 8                         |
| NUnit                                | 3.0.0-alpha-5            | 4.4.0      | Incompatible with .NET 8                         |
| Unity                                | 3.0.1304.1               | 5.11.10    | Incompatible with .NET 8                         |
| Unity.Mvc5                           | 1.1                      | (remove)   | No supported version for .NET 8 (remove)         |

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### MVC5_Testing_1.csproj modifications

Project properties changes:
  - Target framework should be changed from `net48` to `net8.0`
  - Project file must be converted to SDK-style format

NuGet packages changes:
  - Unity should be updated from `3.0.1304.1` to `5.11.10` (*incompatible with .NET 8*)
  - Unity.Mvc5 should be removed (no supported version for .NET 8; replace DI with built-in or another container like Microsoft.Extensions.DependencyInjection)
  - EntityFramework should be updated from `6.1.1` to `6.5.1` (*deprecated & update recommended*)
  - Microsoft.AspNet.Mvc should be removed (functionality included with framework)
  - Microsoft.AspNet.Razor should be removed (functionality included with framework)
  - Microsoft.AspNet.WebPages should be removed (functionality included with framework)
  - Microsoft.Web.Infrastructure should be removed (functionality included with framework)
  - bootstrap should be updated from `3.0.0` to `5.3.8` (*security vulnerability*)
  - jQuery should be updated from `1.10.2` to `3.7.1` (*security vulnerability*)
  - jQuery.Validation should be updated from `1.11.1` to `1.21.0` (*security vulnerability*)
  - Microsoft.jQuery.Unobtrusive.Validation should be updated from `3.2.2` to `4.0.0` (*deprecated*)

Feature upgrades:
  - Migrate Global.asax application startup logic to Program.cs / minimal hosting model (Feature.1000)
  - Replace RouteCollection registrations (RouteConfig) with endpoint routing via app.MapControllerRoute (Feature.0002)
  - Replace Unity + Unity.Mvc5 with Microsoft.Extensions.DependencyInjection (or compatible container) and configure controllers via services.AddControllersWithViews().

Other changes:
  - Update folder structure: remove App_Start configs after migration (RouteConfig.cs, UnityConfig.cs, FilterConfig.cs if present) once logic moved.
  - Adjust web.config: remove system.web / compilation / httpModules specifics not supported; migrate to appsettings.json if needed.
  - Update bundle references (if any) to static script and style includes or use modern build tooling.

#### ControllerTest.csproj modifications

Project properties changes:
  - Target framework should be changed from `net48` to `net8.0`
  - Project file must be converted to SDK-style format

NuGet packages changes:
  - Moq should be updated from `4.2.1502.0911` to `4.20.72` (*incompatible with .NET 8*)
  - NUnit should be updated from `3.0.0-alpha-5` to `4.4.0` (*incompatible with .NET 8*)
  - EntityFramework should be updated from `6.1.2` to `6.5.1` (*deprecated & update recommended*)
  - Microsoft.AspNet.Mvc should be removed (functionality included with framework)
  - Microsoft.AspNet.Razor should be removed (functionality included with framework)
  - Microsoft.AspNet.WebPages should be removed (functionality included with framework)
  - Microsoft.Web.Infrastructure should be removed (functionality included with framework)

Other changes:
  - Update test initialization to new hosting pattern: use WebApplicationFactory or minimal host abstractions if integration-style tests exist.
  - Adjust any references to HttpContext.Current or System.Web types to ASP.NET Core equivalents (IHttpContextAccessor, etc.).
  - Ensure test project references the main project via ProjectReference after conversion.
