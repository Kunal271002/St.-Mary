using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using StMary.Data;
using StMary.Services;
using Hangfire;
using ServiceLayer = StMary.Services.ServiceLayer;
using Microsoft.Extensions.FileProviders;
using StMary.Models;


Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();
Log.Information("StMary Application starting up!");
try
{
    var builder = WebApplication.CreateBuilder(args);
    var configuration = builder.Configuration;

    var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    //Add Serilog
    builder.Services.AddSerilog((services, lc) => lc
    .ReadFrom.Configuration(configuration.GetRequiredSection("Serilog"))
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

    // Add SQL Server
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    // Add Hangfire services.
    builder.Services.AddHangfire(configuration => configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSerilogLogProvider()
        .UseSqlServerStorage(connectionString));
    builder.Services.AddHangfireServer();


    // Add services to the container.
    // Add Identity
    builder.Services.AddDefaultIdentity<MyUser>(options => options.SignIn.RequireConfirmedAccount = true)
        .AddEntityFrameworkStores<ApplicationDbContext>();
    builder.Services.Configure<IdentityOptions>(options =>
    {
        // Password settings.
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
        options.Password.RequiredLength = 6;
        options.Password.RequiredUniqueChars = 1;

        // Lockout settings.
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        // User settings.
        options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        options.User.RequireUniqueEmail = false;

        //

    });

    builder.Services.ConfigureApplicationCookie(options =>
    {
        // Cookie settings
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(5);

        options.LoginPath = "/Manage/Account/Login";
        options.AccessDeniedPath = "/Manage/Account/AccessDenied";
        options.SlidingExpiration = true;
    });


    //Email Service, Add MailKit
    builder.Services.Configure<EmailSettings>(configuration.GetRequiredSection("EmailServiceSettings").Bind);
    builder.Services.AddScoped<IServiceLayer, ServiceLayer>();
    builder.Services.AddScoped<IMailService, MailService>();
    builder.Services.AddScoped<IRecurringEmailService, RecurringEmailService>();

    builder.Services.AddRazorPages();

    await using var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();
    }
    else
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for produ998 ction scenarios, see https://aka.ms/aspnetcore-hsts.
        //app.UseHsts();
    }
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseSerilogRequestLogging();
    app.MapControllerRoute(
          name: "areas",
          pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
        );
    app.MapRazorPages();
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAuthorizationFilter() }
    });
    app.MapHangfireDashboard();


    await app.RunAsync();
    Log.Information("StMary stopped cleanly. No problems");
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "An unhandled exception occurred during bootstrapping");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}