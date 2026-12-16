using AiSdkSampleBrowser.Services;
using Syncfusion.Licensing;

var builder = WebApplication.CreateBuilder(args);
var licensePath = Path.Combine(Directory.GetCurrentDirectory(), "SyncfusionLicense.txt");
var licenseKey = File.Exists(licensePath) ? File.ReadAllText(licensePath).Trim() : null;
if (!string.IsNullOrWhiteSpace(licenseKey))
    SyncfusionLicenseProvider.RegisterLicense(licenseKey);
// No request carries more than a prompt, a few options or a key: larger bodies get 413.
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 256 * 1024);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
// The provider connection is one shared session per server process, held in memory only.
builder.Services.AddSingleton<ProviderSession>();
builder.Services.AddScoped<BrowserSessions>();
builder.Services.AddSingleton<Ej2Assets>();
builder.Services.AddSampleModules();
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);

var app = builder.Build();
app.Services.GetRequiredService<Ej2Assets>().Check(app.Logger);
app.UseStaticFiles();
app.UseRouting();
app.UseSameOriginApi();
app.UseOnlineVisitorGuard();
app.MapAiEndpoints();
app.MapSourceEndpoint();
app.MapSampleModules();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
