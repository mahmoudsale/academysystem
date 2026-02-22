

using Academy.Model;
using Academy.Model.Resources;
using Academy.MVC;
using Academy.MVC.BackgroundJos;
using Academy.MVC.DataSeeder;
using Academy.MVC.Filters;
using Academy.MVC.Middleware;
using Academy.MVC.NotificationManager;
using Academy.Repository;
using Academy.Repository.Implementation;
using Academy.Repository.Interface;
using Academy.Services;
using Academy.Shared;
using Academy.Shared.Configuration;
using Academy.Shared.ConnectionFactory;
using Hangfire;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using Serilog;
using System.Globalization;

// ---------------------------------------------------------
// 🔵 1) Configure and Initialize Serilog BEFORE builder.Build()
// ---------------------------------------------------------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build())
    .Enrich.FromLogContext()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);


// Use Serilog for logging
builder.Host.UseSerilog();

// ---------------------------------------------------------
// 🔵 2) Your Services
// ---------------------------------------------------------

builder.Services.AddLocalization(options => { options.ResourcesPath = "Resources"; });

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<SiteSettingFilter>();
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter());
})
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
        {
            return factory.Create(typeof(ModelResources));
        };
    })
    .AddRazorRuntimeCompilation();

// Register MemoryCache
builder.Services.AddMemoryCache();

builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection("ConnectionStrings"));
builder.Services.AddScoped<IGenericConnectionFactory, GenericConnectionFactory>();
builder.Services.AddScoped<IGenericDapperRepository, GenericDapperRepository>();
builder.Services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
builder.Services.AddScoped<IServiceWrapper, ServiceWrapper>();
builder.Services.AddScoped<ITimeZoneConverter, TimeZoneConverter>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
builder.Services.AddHostedService<QueuedHostedService>();
builder.Services.AddScoped<IEmailTemplateRenderer, EmailTemplateRenderer>();
builder.Services.AddScoped<INotificationManager, NotificationManager>();
builder.Services.AddScoped<IMessageService, MessageService>();

builder.Services.AddHttpClient<WhatsAppBusinessApiService>();
builder.Services.AddScoped<WhatsAppTokenManager>();
builder.Services.AddScoped<WhatsAppTemplateService>();
builder.Services.AddMemoryCache();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<S3Service>();
builder.Services.AddScoped<PayPalService>();

builder.Services.AddSignalR(options =>
{
    //options.UserIdentifier = (context) => context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
               .AddCookie(options =>
               {
                   options.LoginPath = "/Account/Login";
                   options.LogoutPath = "/Account/Logout";
                   options.ExpireTimeSpan = TimeSpan.FromHours(8);
                   options.SlidingExpiration = true;
               });

builder.Services.AddSingleton<CommonLocalizationService>(provider =>
{
    var factory = provider.GetService<IStringLocalizerFactory>();
    return new CommonLocalizationService(factory, "IQRA");
});

// 🔹 Hangfire
builder.Services.AddHangfire(config =>
config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
      .UseSimpleAssemblyNameTypeSerializer()
      .UseRecommendedSerializerSettings()
      .UseSqlServerStorage(builder.Configuration.GetConnectionString("DBConnection"),
          new Hangfire.SqlServer.SqlServerStorageOptions
          {
              SchemaName = "HangFire",
              PrepareSchemaIfNecessary = true,
              QueuePollInterval = TimeSpan.FromSeconds(15),
              SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
              CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
              UseRecommendedIsolationLevel = true,
              DisableGlobalLocks = true,
          })
      .WithJobExpirationTimeout(TimeSpan.FromMinutes(1)));

builder.Services.AddHangfireServer();
GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 0 });

// ---------------------------------------------------------
// 🔵 3) Build App
// ---------------------------------------------------------
var app = builder.Build();
AppServices.RootProvider = app.Services;


// ---------------------------------------------------------
// 🔵 Load Global Site Settings ONE TIME at startup
// ---------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var serviceWrapper = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
    var result = await serviceWrapper.SiteSettingService.Get();

    if (result.Success)
    {
        GlobalSiteSettings.Settings = result.Data; // store globally
    }
}

// ---------------------------------------------------------
// 🔵 4) Middleware
// ---------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Localization
var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("ar-EG")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ar-EG"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

localizationOptions.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());
localizationOptions.RequestCultureProviders.Insert(1, new QueryStringRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);

app.UseRouting();

// 🔥 Your custom exception middleware (Serilog will log errors automatically)
app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Website}/{action=Home}/{id?}")
    .WithStaticAssets();

app.MapHub<Academy.MVC.Hubs.ChatHub>("/chatHub");
app.MapHub<Academy.MVC.Hubs.WhatsAppChatHub>("/whatsappChatHub");

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});


// ---------------------------------------------------------
// 🔥 REMOVE ALL OLD RECURRING JOBS ON APPLICATION STARTUP
// ---------------------------------------------------------  

//var monitor = JobStorage.Current.GetMonitoringApi();
//// Succeeded jobs
//foreach (var job in monitor.SucceededJobs(0, int.MaxValue))
//    BackgroundJob.Delete(job.Key);
RecurringJob.RemoveIfExists("DailyReminderForTasks");


// Recurring Jobs
RecurringJob.AddOrUpdate<BackgroundjobManager>("DailyReminderForTasks",
                       x => x.SendMessageRemindersAsync(),
                       Cron.Minutely()
                   );

// Seed default user
await DatabaseSeeder.SeedDefaultUserAsync(app.Services);

// ---------------------------------------------------------
// 🔵 5) Run App
// ---------------------------------------------------------
app.Run();
