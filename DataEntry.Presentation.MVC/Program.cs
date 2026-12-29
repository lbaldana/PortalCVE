using DataEntry.Client.Application.Options;
using DataEntry.Presentation.MVC;
using DataEntry.Presentation.MVC.Filters;
using DataEntry.Presentation.MVC.Handlers;
using DataEntry.Presentation.MVC.Helpers;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);


// Logging: log4net
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");


builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

builder.Logging.AddFilter("Microsoft.IdentityModel", LogLevel.Warning);
builder.Logging.AddFilter("IdentityModel", LogLevel.Warning);
builder.Logging.AddFilter("MSAL", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.Identity", LogLevel.Error);
builder.Logging.AddFilter("Microsoft.Identity.Web", LogLevel.Warning);
builder.Logging.AddFilter("Microsoft.Identity.Web.TokenAcquisition", LogLevel.None);



// Somente sua aplicação com nível Information
builder.Logging.AddFilter("DataEntry", LogLevel.Information);





builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<LoggedUserHelper>();


builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .EnableTokenAcquisitionToCallDownstreamApi()
    .AddDownstreamApi("MyApi", builder.Configuration.GetSection("DownstreamApi"))
    .AddInMemoryTokenCaches();

builder.Services.AddScoped<DownstreamApiHelper>();

builder.Services.AddTransient<UserIdHeaderHandler>();

builder.Services.AddHttpContextAccessor();

// Aqui a configuração do HttpClient nomeado "MyApi"
builder.Services.AddHttpClient("MyApi")
    .AddHttpMessageHandler<UserIdHeaderHandler>();


// Validação padrão de certificado - Certificado SSL válido e confiável.
builder.Services.AddHttpClient("MyApi")
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new HttpClientHandler();

#if DEBUG
        // Aceita qualquer certificado SSL.
        handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
#endif

        return handler;
    });




builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CustomAuthorizeFilter>();
}).AddViewLocalization().AddDataAnnotationsLocalization();
//.AddRazorRuntimeCompilation();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


builder.Services.Configure<FeatureOptions>(
    builder.Configuration.GetSection("FeatureOptions")
);

builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
    options.Preload = true;
});


var supportedCultures = new[] { "pt-BR", "en-US", "es-ES" }
    .Select(c => new CultureInfo(c)).ToList();

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures(supportedCultures.Select(c => c.Name).ToArray())
    .AddSupportedUICultures(supportedCultures.Select(c => c.Name).ToArray());

var app = builder.Build();
app.UseSession();
app.UseRequestLocalization(localizationOptions);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseCookiePolicy(new CookiePolicyOptions
{
    HttpOnly = HttpOnlyPolicy.Always,
    Secure = CookieSecurePolicy.Always
});

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = false
});

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    await next();
});

app.UseRouting();

app.UseAuthentication();
app.UseMiddleware<MsalExceptionHandlerMiddleware>();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
