# MyLegacyApp — .NET 10.0 Migration Assessment Summary

---

## Executive Summary

**MyLegacyApp** is a monolithic ASP.NET MVC 5 + Web API 2 web application currently targeting **.NET Framework 4.8**. The assessment identifies a clear and structured migration path to **.NET 10.0**, requiring project file modernization, startup pipeline replacement, and a significant package overhaul. The migration involves replacing the legacy `System.Web`-based hosting model with the modern ASP.NET Core minimal hosting pattern, removing 12 incompatible legacy packages, and updating 3 retained packages to .NET 10.0-compatible versions.

---

## Project-Level Analysis

| Property | Details |
|---|---|
| **Project Name** | MyLegacyApp |
| **Current Framework** | .NET Framework 4.8 (`net48`) |
| **Target Framework** | .NET 10.0 (`net10.0`) |
| **Project Type** | ASP.NET MVC 5 + Web API 2 Web Application |
| **Architecture** | Monolith — Controllers, Models, Repositories, HelpPage area |
| **Startup Mechanism** | `Global.asax` / `Global.asax.cs` → `Program.cs` (Minimal Hosting) |
| **Configuration Files** | `Web.config` / `Web.*.config` → `appsettings.json` |
| **App_Start Files** | `BundleConfig`, `FilterConfig`, `RouteConfig`, `WebApiConfig` → consolidated into `Program.cs` |
| **APIs Not Upgradeable** | 143 |
| **NuGet Packages Not Upgradeable** | 10 |
| **Linux Recommendations** | 63 |

---

## Package-Level Analysis

### Packages Requiring Removal

| Package | Current Version | Reason for Removal |
|---|---|---|
| `Microsoft.AspNet.Mvc` | 5.2.9 | Replaced by built-in ASP.NET Core MVC in .NET 10.0 |
| `Microsoft.AspNet.Razor` | 3.2.9 | Replaced by built-in Razor engine in .NET 10.0 |
| `Microsoft.AspNet.WebApi` | 5.2.9 | Replaced by built-in ASP.NET Core Web API in .NET 10.0 |
| `Microsoft.AspNet.WebApi.Client` | 5.2.9 | Replaced by built-in `HttpClient` in .NET 10.0 |
| `Microsoft.AspNet.WebApi.Core` | 5.2.9 | Replaced by built-in ASP.NET Core in .NET 10.0 |
| `Microsoft.AspNet.WebApi.HelpPage` | 5.2.9 | Legacy HelpPage area incompatible with .NET 10.0 |
| `Microsoft.AspNet.WebApi.WebHost` | 5.2.9 | IIS hosting model replaced by ASP.NET Core hosting in .NET 10.0 |
| `Microsoft.AspNet.WebPages` | 3.2.9 | Replaced by Razor Pages in ASP.NET Core / .NET 10.0 |
| `Microsoft.AspNet.Web.Optimization` | 1.1.3 | Bundling/minification handled natively in .NET 10.0 |
| `Antlr` | 3.5.0.2 | Incompatible with .NET 10.0; no active usage path forward |
| `WebGrease` | 1.6.0 | Incompatible with .NET 10.0; superseded by modern asset tooling |
| `jQuery` | 3.7.0 | Not a .NET library; to be served as a static asset directly |

### Packages Requiring Updates

| Package | Current Version | Action |
|---|---|---|
| `Newtonsoft.Json` | 13.0.3 | Update to latest .NET 10.0-compatible version; retain as JSON serialization library |
| `bootstrap` | 5.2.3 | Update to latest .NET 10.0-compatible version; update static file references accordingly |
| `Modernizr` | 2.8.3 | Update to latest .NET 10.0-compatible version; update script references accordingly |

---

## External Dependencies

The proposed solution is optimized to benefit from integration with the **Amazon Web Services** ecosystem. AWS-native services for configuration management (AWS Systems Manager Parameter Store), secrets handling (AWS Secrets Manager), logging and observability (Amazon CloudWatch), and container hosting (AWS App Runner, Amazon ECS) align naturally with the ASP.NET Core hosting model introduced in this migration.

---

## Modernization Complexity

The overall modernization complexity is assessed as **Medium**. **The goal of the AWS Transform is to perform these transformations for you.**

### 6.1 Individual Project Complexity

| Project | Complexity | Primary Driver |
|---|---|---|
| MyLegacyApp | Medium | Large volume of incompatible APIs (143), legacy `System.Web` startup pipeline, and 12 package removals with associated code-level changes |

### 6.2 Key Factors Contributing to Complexity

The **Medium** complexity rating reflects the following considerations:

- The assessment tool reports a **Low** base complexity score for the project structure itself, indicating the codebase is not architecturally convoluted.
- However, **143 non-upgradeable API usages** introduce a meaningful expert remediation surface — these are `System.Web`, `HttpApplication`, and legacy MVC/Web API APIs that have no direct drop-in equivalents and require pattern-level rewrites.
- **12 package removals** represent a broad sweep of the dependency graph, each with associated namespace and usage cleanup across the codebase.
- The **`Global.asax` → `Program.cs`** transition requires rebuilding the entire application startup pipeline, including middleware ordering, route registration, and filter configuration.
- The **63 Linux readiness recommendations** signal platform-specific concerns (e.g., file path casing, Windows-only APIs) that require expert review when targeting cross-platform or containerized deployment.
- The **3 retained packages** (`Newtonsoft.Json`, `bootstrap`, `Modernizr`) are straightforward version bumps and do not materially increase complexity.

---

## Key Findings and Insights From the Assessment

### Key Challenges

| # | Finding | Severity |
|---|---|---|
| 1 | **143 non-upgradeable API usages** — heavy reliance on `System.Web` and legacy ASP.NET APIs with no direct equivalents in .NET 10.0 | High |
| 2 | **Full startup pipeline replacement** — `Global.asax`, `App_Start` configuration classes, and `Web.config` must all be replaced with ASP.NET Core equivalents | High |
| 3 | **10 non-upgradeable NuGet packages** — the entire legacy ASP.NET MVC/Web API/Razor/Optimization dependency tree must be removed and replaced | Medium |
| 4 | **63 Linux readiness gaps** — Windows-specific assumptions in the codebase require expert remediation for cross-platform or cloud-native deployment targets | Medium |
| 5 | **HelpPage area deprecation** — `Microsoft.AspNet.WebApi.HelpPage` has no direct equivalent; API documentation must migrate to a modern alternative (e.g., Swashbuckle/OpenAPI) | Medium |
| 6 | **Bundling and minification overhaul** — `Microsoft.AspNet.Web.Optimization` and `WebGrease` are removed; a modern static asset pipeline must be established | Low |
| 7 | **jQuery as a static asset** — jQuery must transition from a NuGet-managed package to a directly referenced static file or CDN reference | Low |

### Key Insights

- The application's **monolithic, single-project structure** is an advantage — there are no inter-project dependency resolution complexities to navigate.
- **Newtonsoft.Json is retained** as the serialization library, avoiding a disruptive API migration to `System.Text.Json`.
- The SDK-style `.csproj` transformation significantly reduces project file verbosity and eliminates the need for explicit `<Compile>` and `<Content>` item declarations.
- The ASP.NET Core **minimal hosting model** (`WebApplication.CreateBuilder()`) directly maps to the responsibilities currently spread across `Global.asax`, `RouteConfig`, `FilterConfig`, `BundleConfig`, and `WebApiConfig`.

---

## Next Steps

Based on the provided analysis, we have created a transformation plan titled `transformation-plan.md` for your review. Please review, edit, and submit this plan to AWS Transform to modernize your **MyLegacyApp** solution. Once the transformation is completed by AWS Transform, you can review the results in the `TransformationSummaryReport.md` and view the next steps in the `NextSteps.md` file. If the transformation is partially successful, you can choose to re-transform the solution to address any remaining errors. This will utilize the `NextSteps.md` file as input to the new transformation plan generated by AWS Transform. For all items that are not resolvable by AWS Transform, you can use the code companion of your choice leveraging the `NextSteps.md` file as input, or manually fix them.