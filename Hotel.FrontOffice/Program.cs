using Hotel.FrontOffice.Data;
using Hotel.FrontOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

// CONFIGURATION DES LOGS

var dossierLogs = Path.Combine(
    Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),
    "HotelManagement",
    "Logs",
    "FrontOffice");

Directory.CreateDirectory(dossierLogs);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override(
        "Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override(
        "Microsoft.EntityFrameworkCore",
        LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        Path.Combine(dossierLogs, "frontoffice-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        fileSizeLimitBytes: 10 * 1024 * 1024,
        rollOnFileSizeLimit: true,
        shared: true)
    .CreateLogger();

try
{
    Log.Information("Demarrage du FrontOffice");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // CONNEXION A LA BASE DE DONNEES

    var connectionString =
        builder.Configuration.GetConnectionString(
            "DefaultConnection")
        ?? throw new InvalidOperationException(
            "Connection string 'DefaultConnection' not found.");

    builder.Services.AddDbContext<ApplicationDbContext>(
        options => options.UseSqlServer(connectionString));

    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    // AUTHENTIFICATION ET ROLES

    builder.Services.AddDefaultIdentity<IdentityUser>(
        options =>
        {
            options.SignIn.RequireConfirmedAccount = true;

            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>();

    // AUTORISATION DES CLIENTS ACTIFS

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("ClientActif", policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireRole("Client");

            policy.AddRequirements(
                new ClientActifRequirement());
        });
    });

    builder.Services.AddScoped<
        IAuthorizationHandler,
        ClientActifHandler>();

    // SERVICES

    builder.Services.AddControllersWithViews();

    builder.Services.AddScoped<EmailService>();

    builder.Services.AddScoped<
        IEmailSender, IdentityEmailSender>();

    builder.Services.AddScoped<TarifService>();

    builder.Services.AddScoped<DisponibiliteService>();

    var app = builder.Build();

    // INITIALISATION DES COMPTES

    using (var scope = app.Services.CreateScope())
    {
        await IdentitySeeder.InitialiserAsync(
            scope.ServiceProvider);

        await ClientSeeder.SynchroniserAsync(
            scope.ServiceProvider);
    }

    Log.Information(
        "Initialisation des comptes terminee");

    // CONFIGURATION DE L'APPLICATION

    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");

        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    // JOURNALISATION DES REQUETES HTTP

    app.UseSerilogRequestLogging();

    app.UseRouting();

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapStaticAssets();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    app.MapRazorPages().WithStaticAssets();

    Log.Information("FrontOffice pret");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(
        ex,
        "Arret inattendu du FrontOffice");

    throw;
}
finally
{
    Log.Information("Arret du FrontOffice");

    Log.CloseAndFlush();
}