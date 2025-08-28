# .NET 8.0 Upgrade Report

## Project target framework modifications

| Project name                               | Old Target Framework    | New Target Framework | Commits                                        |
|:------------------------------------------|:-----------------------:|:--------------------:|------------------------------------------------|
| MVC5_Testing_1\MVC5_Testing_1.csproj      | .NETFramework,Version=v4.8 | net8.0            | 58de5f65, 9c503500, 9de65bed                  |
| ControllerTest\ControllerTest.csproj      | .NETFramework,Version=v4.8 | net8.0            | ac0fd9b0, 0ed2a97b                            |

## NuGet Packages

| Package Name                             | Old Version      | New Version | Commit Id     |
|:----------------------------------------|:----------------:|:-----------:|---------------|
| bootstrap                               | 3.0.0            | 5.3.8       | ab446efb      |
| EntityFramework                         | 6.1.1;6.1.2      | 6.5.1       | ab446efb, 9feb4f1b |
| jQuery                                  | 1.10.2           | 3.7.1       | ab446efb      |
| jQuery.Validation                       | 1.11.1           | 1.21.0      | ab446efb      |
| Microsoft.jQuery.Unobtrusive.Validation | 3.2.2            | 4.0.0       | ab446efb      |
| Moq                                     | 4.2.1502.0911    | 4.20.72     | 9feb4f1b      |
| NUnit                                   | 3.0.0-alpha-5    | 4.4.0       | 9feb4f1b      |
| Unity                                   | 3.0.1304.1       | 5.11.10     | ab446efb      |

## All commits

| Commit ID              | Description                                                          |
|:-----------------------|:---------------------------------------------------------------------|
| c916bffb               | Commit upgrade plan                                                  |
| f756fdf8               | EntityFramework initialization feature upgraded                      |
| b185c754               | Update model path in CompanyEDMX.Designer.cs                         |
| 9c503500               | Project converted to SDK-style format                                |
| 55a04343               | Fix CompanyEntities.cs OnModelCreating method                        |
| 248d5444               | Routes registration feature upgraded                                 |
| da91d5f6               | Remove System.Web.Routing reference                                  |
| 7b5f288c               | Fix duplicate Departments property                                   |
| a067f994               | Remove System.Web.Routing reference                                  |
| 76ab7aba               | Commit changes before fixing errors                                  |
| 58de5f65               | Upgrade to .NET 8 and migrate NuGet packages to csproj               |
| 7c00bde3               | Fix Microsoft.Practices.Unity namespace                              |
| 9de65bed               | Application initialization feature upgraded                          |
| 1e82ccbb               | Remove System.Web references                                         |
| ab446efb               | Update package versions in MVC5_Testing_1.csproj                     |
| 3e30799b               | Fix DepartmentAccess constructor parameter                           |
| 8e7a1980               | Fix duplicate Employees property                                     |
| f65c5bb8               | Store final changes for step 'Upgrade MVC5_Testing_1\MVC5_Testing_1.csproj' |
| 84d36e8f               | Fix duplicate EmployeeInfoes property                                |
| eb0e6bdd               | Fix routing namespaces                                               |
| 02f43e69               | Add correct RouteCollection namespace                                |
| 1cbce4b6               | Replace System.Web.Mvc with Microsoft.AspNetCore.Routing             |
| ac0fd9b0               | Project converted to SDK-style format                                |
| 79d49909               | Store final changes for step 'Upgrade ControllerTest\ControllerTest.csproj' |
| 95a4a305               | Fix RedirectToRouteResult casting                                    |
| 49237bb7               | Fix ViewResult casting                                               |
| 14894847               | Use explicit ViewResult casting                                      |
| 0ed2a97b               | Update ControllerTest.csproj to target net8.0                        |
| 89ceee27               | Fix ViewResult casting issues                                        |
| 4f90b704               | Fix RedirectToRouteResult casting                                    |
| c75ba657               | Replace System.Web.Mvc references                                    |
| 9feb4f1b               | Update package versions in ControllerTest.csproj                     |
| 4e4b50a4               | Commit changes before fixing errors                                  |
| d4b360b8               | Fix ViewResult type issues                                           |
| 97b72cb5               | Commit changes before fixing errors                                  |
| 3d40228e               | Fix RedirectToRouteResult casting issues                             |

## Project feature upgrades

Contains summary of modifications made to the project assets during different upgrade stages.

### MVC5_Testing_1

Here is what changed for the project during upgrade:

- Routes registration feature upgraded: Added Program.cs with .NET 8.0 style route mappings, removing RouteConfig.cs and route registration through RouteCollection
- EntityFramework initialization feature upgraded: Added CompanyEntities.cs with constructor-based connection string injection and configured EF in Program.cs
- Application initialization feature upgraded: Replaced Global.asax.cs with Program.cs, migrated Unity dependency injection to ASP.NET Core services
- Project converted to SDK-style format
- Target framework changed from .NET Framework 4.8 to .NET 8.0
- Updated security-vulnerable packages: bootstrap, jQuery, jQuery.Validation
- Updated incompatible packages: Unity

### ControllerTest

Here is what changed for the project during upgrade:

- Project converted to SDK-style format
- Target framework changed from .NET Framework 4.8 to .NET 8.0
- Updated incompatible packages: Moq, NUnit
- Added Microsoft.AspNetCore.Mvc and Microsoft.AspNetCore.Mvc.ViewFeatures references
- Modified test files to work with ASP.NET Core MVC controllers

## Next steps

- Fix the unit tests - The test execution is currently failing. The tests need to be further updated to properly test the ASP.NET Core MVC controllers.
- Review and update views to be compatible with ASP.NET Core MVC conventions
- Consider replacing EntityFramework 6.x with Entity Framework Core for better .NET Core integration
- Find an alternative for Unity.Mvc5 as it doesn't have a supported version for .NET 8.0