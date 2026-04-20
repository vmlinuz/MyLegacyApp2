# Next Steps

## Issues resolved
- Transformed MyLegacyApp.csproj to net10.0

## Summary

The transformation appears to have completed successfully. No build errors were detected across any of the projects in the solution. The project `MyLegacyApp` has been migrated to cross-platform .NET without producing any compilation or build failures.

## Validation

### 1. Restore Dependencies

Run the following command from the solution root to confirm all NuGet packages resolve correctly:

```bash
dotnet restore
```

Verify that no warnings or errors appear related to missing or incompatible packages.

### 2. Build the Solution

Perform a full build to confirm the clean state holds outside of the initial transformation:

```bash
dotnet build --configuration Release
```

Review the output for any warnings that may indicate deprecated APIs, nullable reference issues, or platform compatibility concerns, even if they do not cause outright failures.

### 3. Run the Test Suite

If the solution contains test projects, execute them to verify runtime behavior matches expectations:

```bash
dotnet test --configuration Release
```

Review test results carefully. A successful build does not guarantee that runtime behavior is identical to the original legacy application.

### 4. Check Target Framework Compatibility

Open `MyLegacyApp.csproj` and confirm the `<TargetFramework>` element targets the intended .NET version (e.g., `net8.0`). Ensure this aligns with the runtime environment where the application will be deployed.

### 5. Review Platform-Specific Code

Search the codebase for any APIs that were previously Windows-only, such as those in the following namespaces:

- `Microsoft.Win32`
- `System.Windows.Forms`
- `System.Drawing`

If any are present, verify they are either replaced with cross-platform alternatives or guarded with runtime platform checks using `RuntimeInformation.IsOSPlatform(...)`.

### 6. Validate Configuration Files

Check that any configuration files (e.g., `appsettings.json`, connection strings, or environment-specific settings) have been carried over correctly and are compatible with the .NET configuration system (`Microsoft.Extensions.Configuration`).

### 7. Smoke Test the Application

Run the application directly and exercise its primary functionality:

```bash
dotnet run --project MyLegacyApp/MyLegacyApp.csproj --configuration Release
```

Confirm that the application starts without exceptions and behaves as expected.

## Deployment

### 1. Publish a Self-Contained or Framework-Dependent Build

Depending on whether the target machine has .NET installed, choose one of the following:

**Framework-dependent (requires .NET runtime on target machine):**
```bash
dotnet publish MyLegacyApp/MyLegacyApp.csproj --configuration Release --output ./publish
```

**Self-contained (bundles the runtime):**
```bash
dotnet publish MyLegacyApp/MyLegacyApp.csproj --configuration Release --self-contained true --runtime <RID> --output ./publish
```

Replace `<RID>` with the appropriate Runtime Identifier, such as `win-x64`, `linux-x64`, or `osx-x64`.

### 2. Verify Published Output

Navigate to the `./publish` directory and confirm all expected files are present, including configuration files and any static assets the application depends on.

### 3. Test the Published Output

Run the published output directly on the target platform to confirm it operates correctly outside of the development environment:

```bash
./publish/MyLegacyApp
```

or on Windows:

```powershell
.\publish\MyLegacyApp.exe
```