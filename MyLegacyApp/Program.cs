// Migrated from Global.asax / Startup.cs to .NET 10 minimal hosting model.
// Sources consolidated:
//   - Global.asax.cs  (Application_Start)
//   - App_Start/WebApiConfig.cs  (attribute routing + api/{controller}/{id} convention)
//   - App_Start/RouteConfig.cs   ({controller}/{action}/{id} MVC convention)
//   - App_Start/FilterConfig.cs  (HandleErrorAttribute -> UseExceptionHandler)
//   - App_Start/BundleConfig.cs  (static asset serving via UseStaticFiles)
//   - Startup.cs (ConfigureServices / Configure)
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Configuration
// ---------------------------------------------------------------------------
// IConfiguration is available via builder.Configuration.
// Reads appsettings.json, appsettings.{Environment}.json, environment
// variables, and command-line arguments by default.
// Web.config appSettings keys (ClientValidationEnabled, UnobtrusiveJavaScriptEnabled)
// have been migrated to appsettings.json.
MyLegacyApp.ConfigurationManager.Configuration = builder.Configuration;

// ---------------------------------------------------------------------------
// Service registrations  (replaces Startup.ConfigureServices)
// ---------------------------------------------------------------------------

// Registers MVC controllers + Razor views (replaces AreaRegistration.RegisterAllAreas
// and the MVC / Web API controller infrastructure from Global.asax Application_Start).
builder.Services.AddControllersWithViews();

// ---------------------------------------------------------------------------
// Build the application
// ---------------------------------------------------------------------------
var app = builder.Build();

// ---------------------------------------------------------------------------
// Middleware pipeline  (replaces Startup.Configure)
// ---------------------------------------------------------------------------

// FilterConfig.RegisterGlobalFilters registered HandleErrorAttribute.
// In ASP.NET Core the equivalent is UseExceptionHandler / UseDeveloperExceptionPage.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Mirrors HandleErrorAttribute behaviour: catch unhandled exceptions and
    // redirect to the standard error view.
    app.UseExceptionHandler("/Home/Error");
}

// Serve static files from wwwroot (replaces BundleConfig script/style bundles
// and the IIS static-file handler configured in Web.config system.webServer).
app.UseStaticFiles();

// HTTPS redirection (kept from Startup.cs; remove if certs are not configured).
app.UseHttpsRedirection();

// Enable routing middleware before any endpoint-aware middleware.
app.UseRouting();

// Authorization middleware (position between UseRouting and UseEndpoints).
app.UseAuthorization();

// ---------------------------------------------------------------------------
// Endpoint / route registration
// ---------------------------------------------------------------------------

// WebApiConfig.Register called config.MapHttpAttributeRoutes(), which enables
// attribute-based routing for API controllers ([Route], [HttpGet], etc.).
// MapControllers() is the ASP.NET Core equivalent.
app.MapControllers();

// RouteConfig.RegisterRoutes defined the conventional MVC default route:
//   url: "{controller}/{action}/{id}"
//   defaults: controller=Home, action=Index, id=optional
// MapControllerRoute() is the ASP.NET Core equivalent.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// WebApiConfig also registered a conventional Web API route:
//   routeTemplate: "api/{controller}/{id}"
// WeatherController already carries [Route("api/weather")] attribute routing,
// so the attribute route (handled by MapControllers above) takes precedence.
// The conventional fallback below ensures any non-attributed API controllers
// added in the future are still reachable under the api/ prefix.
app.MapControllerRoute(
    name: "defaultApi",
    pattern: "api/{controller}/{id?}");

app.Run();

// Make Program class accessible for integration tests.
public partial class Program { }

namespace MyLegacyApp
{
    /// <summary>
    /// Static accessor for IConfiguration, used by legacy code that previously
    /// relied on System.Configuration.ConfigurationManager.
    /// </summary>
    public static class ConfigurationManager
    {
        public static Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }
    }
}
