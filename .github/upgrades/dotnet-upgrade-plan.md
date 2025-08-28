# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that an .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade MVC5_Testing_1\MVC5_Testing_1.csproj
4. Upgrade ControllerTest\ControllerTest.csproj
5. Run unit tests to validate upgrade in the projects listed below:
   - ControllerTest\ControllerTest.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

Table below contains projects that do belong to the dependency graph for selected projects and should not be included in the upgrade.

| Project name | Description |
|:-------------|:-----------:|
|              |             |

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                           | Current Version   | New Version | Description                                     |
|:--------------------------------------|:----------------:|:-----------:|:------------------------------------------------|
| bootstrap                             | 3.0.0            | 5.3.8       | Security vulnerability                          |
| EntityFramework                       | 6.1.1;6.1.2      | 6.5.1       | Deprecated, recommended for .NET 8.0            |
| jQuery                                | 1.10.2           | 3.7.1       | Security vulnerability                          |
| jQuery.Validation                     | 1.11.1           | 1.21.0      | Security vulnerability                          |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.2          | 4.0.0       | Deprecated                                      |
| Moq                                   | 4.2.1502.0911    | 4.20.72     | Incompatible with .NET 8.0                      |
| NUnit                                 | 3.0.0-alpha-5    | 4.4.0       | Incompatible with .NET 8.0                      |
| Unity                                 | 3.0.1304.1       | 5.11.10     | Incompatible with .NET 8.0                      |

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### MVC5_Testing_1\MVC5_Testing_1.csproj modifications

Project properties changes:
  - Target framework should be changed from `.NETFramework,Version=v4.8` to `net8.0`

NuGet packages changes:
  - Microsoft.AspNet.Mvc should be removed (functionality included with new framework reference)
  - Microsoft.AspNet.Razor should be removed (functionality included with new framework reference)
  - Microsoft.AspNet.WebPages should be removed (functionality included with new framework reference)
  - Microsoft.Web.Infrastructure should be removed (functionality included with new framework reference)
  - bootstrap should be updated from `3.0.0` to `5.3.8` (*security vulnerability*)
  - EntityFramework should be updated from `6.1.1` to `6.5.1` (*deprecated, recommended for .NET 8.0*)
  - jQuery should be updated from `1.10.2` to `3.7.1` (*security vulnerability*)
  - jQuery.Validation should be updated from `1.11.1` to `1.21.0` (*security vulnerability*)
  - Microsoft.jQuery.Unobtrusive.Validation should be updated from `3.2.2` to `4.0.0` (*deprecated*)
  - Unity should be updated from `3.0.1304.1` to `5.11.10` (*incompatible with .NET 8.0*)
  - Unity.Mvc5 has no supported version for .NET 8.0 and might need alternative implementation

Feature upgrades:
  - Routes registration via RouteCollection needs to be converted to the route mappings on the application object
  - Classic EntityFramework initialization needs to be adjusted for .NET Core
  - Convert application initialization code from Global.asax.cs to .NET Core and clean up Global.asax.cs

Other changes:
  - Project file needs to be converted to SDK-style

#### ControllerTest\ControllerTest.csproj modifications

Project properties changes:
  - Target framework should be changed from `.NETFramework,Version=v4.8` to `net8.0`

NuGet packages changes:
  - Microsoft.AspNet.Mvc should be removed (functionality included with new framework reference)
  - Microsoft.AspNet.Razor should be removed (functionality included with new framework reference)
  - Microsoft.AspNet.WebPages should be removed (functionality included with new framework reference)
  - Microsoft.Web.Infrastructure should be removed (functionality included with new framework reference)
  - EntityFramework should be updated from `6.1.2` to `6.5.1` (*deprecated, recommended for .NET 8.0*)
  - Moq should be updated from `4.2.1502.0911` to `4.20.72` (*incompatible with .NET 8.0*)
  - NUnit should be updated from `3.0.0-alpha-5` to `4.4.0` (*incompatible with .NET 8.0*)

Other changes:
  - Project file needs to be converted to SDK-style