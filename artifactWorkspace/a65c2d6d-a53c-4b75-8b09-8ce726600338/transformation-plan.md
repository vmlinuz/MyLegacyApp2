<!--
## Transformation Plan

### How to Modify This Plan

You can modify this transformation plan by editing the sections below. Here's what you can change:

**Step Descriptions**: Edit the text under each `## Step Name` to change what the step does
**Step Names**: Change the `## Step Name` headers to rename steps
**Add/Remove Steps**: Add new `## Step Name` sections or delete existing ones
**Substep Modifications**: Edit `### Substep Name` sections within each step

### Important Guidelines

1. **Keep the structure**: Maintain the `##` for main steps and `###` for substeps
2. **Be specific**: Provide clear, actionable descriptions for each step
3. **Reference files**: You can reference specific files or folders in your project
4. **Add examples**: Include code examples in your descriptions if helpful

Further Customization Steps (Optional)

1. Create a folder called "customTransformation" in your solution root directory (same level as your .sln file) - Only needed if you want to provide reference files

2. Put any supporting files you want the transformation to reference (code examples, git diffs, configuration files, reference implementations, etc.) in the folder

The following custom transformation is currently supported:

 **Coding pattern** - Enforce coding styles or implement specific coding patterns

### Instructions
Provide detailed instructions in natural language in the customization section at the bottom and uncomment it. You can include examples or reference specific files for context (examples and file references are optional).
-->


# Objective

Here is a plan based on assessment of your MyLegacyApp solution to migrate it to .NET 10.0. The migration will involve project file transformation, configuration modernization (Global.asax → Program.cs), and package updates. MyLegacyApp is a .NET Framework 4.8 ASP.NET MVC 5 + Web API 2 web application with a Global.asax startup and several legacy NuGet packages that require removal or update.

## Structural Transformation

Transform project structure and configurations for target framework .NET 10.0 compatibility

### Transform MyLegacyApp.csproj to .NET 10.0 SDK-style format

Convert the legacy non-SDK .csproj to modern SDK-style format targeting net10.0

### Convert Global.asax startup to Program.cs pattern

Migrate Global.asax / Global.asax.cs application startup to .NET 10.0 minimal hosting Program.cs

### Package version updates for MyLegacyApp

Update all remaining package references in MyLegacyApp.csproj to versions compatible with .NET 10.0

## Package Updates and Compatibility

Update third-party NuGet packages and remove incompatible legacy packages for .NET 10.0

### Update Newtonsoft.Json NuGet package

Update Newtonsoft.Json from version 13.0.3 to the latest version compatible with .NET 10.0

### Update bootstrap NuGet package

Update bootstrap from version 5.2.3 to the latest version compatible with .NET 10.0

### Update Modernizr NuGet package

Update Modernizr from version 2.8.3 to the latest version compatible with .NET 10.0

### Remove Antlr NuGet package

Remove the legacy Antlr 3.5.0.2 package reference which is incompatible with .NET 10.0

### Remove WebGrease NuGet package

Remove the legacy WebGrease 1.6.0 package reference which is incompatible with .NET 10.0

### Remove jQuery NuGet package

Remove the jQuery 3.7.0 NuGet package reference (served as static content, not a .NET library)

### Remove Microsoft.AspNet.Mvc NuGet package

Remove Microsoft.AspNet.Mvc 5.2.9 — replaced by built-in ASP.NET Core MVC in .NET 10.0

### Remove Microsoft.AspNet.Razor NuGet package

Remove Microsoft.AspNet.Razor 3.2.9 — replaced by built-in Razor in .NET 10.0

### Remove Microsoft.AspNet.Web.Optimization NuGet package

Remove Microsoft.AspNet.Web.Optimization 1.1.3 — bundling/minification is handled differently in .NET 10.0

### Remove Microsoft.AspNet.WebApi NuGet package

Remove Microsoft.AspNet.WebApi 5.2.9 — replaced by built-in ASP.NET Core Web API in .NET 10.0

### Remove Microsoft.AspNet.WebApi.Client NuGet package

Remove Microsoft.AspNet.WebApi.Client 5.2.9 — replaced by built-in HttpClient in .NET 10.0

### Remove Microsoft.AspNet.WebApi.Core NuGet package

Remove Microsoft.AspNet.WebApi.Core 5.2.9 — replaced by built-in ASP.NET Core in .NET 10.0

### Remove Microsoft.AspNet.WebApi.HelpPage NuGet package

Remove Microsoft.AspNet.WebApi.HelpPage 5.2.9 — legacy HelpPage area not compatible with .NET 10.0

### Remove Microsoft.AspNet.WebApi.WebHost NuGet package

Remove Microsoft.AspNet.WebApi.WebHost 5.2.9 — IIS hosting model replaced by ASP.NET Core hosting in .NET 10.0

### Remove Microsoft.AspNet.WebPages NuGet package

Remove Microsoft.AspNet.WebPages 3.2.9 — replaced by Razor Pages in ASP.NET Core / .NET 10.0


<!-- Uncomment and replace with your own instructions (This feature is only available in us-east-1)
## Customization

Apply customized transformation guided by the user

### Coding pattern

(Replace with your own instruction): Change all variable names in Program.cs to use camelCase naming convention.

Example transformation:

Before:
```csharp
var user_name = "John";
var USER_ID = 123;
```

After:
```csharp
var userName = "John";
var userId = 123;
```
-->
