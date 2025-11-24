using Microsoft.EntityFrameworkCore;
using CarRentalFrontOffice.Data;
using CarRentalFrontOffice.Data.Repositories;
using CarRentalFrontOffice.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Configure DbContext pour MySQL
var serverVersion = new MySqlServerVersion(new Version(8, 0, 21)); // Ajustez selon votre version MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        serverVersion
    ));

// Register Repositories
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IVehiculeRepository, VehiculeRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();

// Register Services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IQRCodeService, QRCodeService>();

// Configure Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure Authentication
builder.Services.AddAuthentication("ClientAuth")
    .AddCookie("ClientAuth", options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Créer automatiquement la base de données si elle n'existe pas
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Tester la connexion
        var canConnect = context.Database.CanConnect();
        Console.WriteLine(canConnect ? "✅ Connexion MySQL réussie!" : "❌ Connexion MySQL échouée");
        
        // Créer la base de données et les tables automatiquement
        context.Database.EnsureCreated();
        Console.WriteLine("✅ Base de données MySQL créée avec succès!");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "❌ Une erreur s'est produite lors de la création de la base de données MySQL.");
        Console.WriteLine($"Erreur détaillée: {ex.Message}");
    }
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();