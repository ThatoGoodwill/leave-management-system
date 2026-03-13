using FIREBASEASPMVC.Interfaces;
using FIREBASEASPMVC.Repositories;
using FIREBASEASPMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
// ✅ Firestore connection service (singleton)
builder.Services.AddSingleton<FirestoreService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILeaveFilterService, LeaveFilterService>();
// ✅ Register repositories and interfaces
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// ✅ Register your leave assignment service
builder.Services.AddScoped<ILeaveAssignmentService, LeaveAssignmentService>();
// Add this with your other service registrations
builder.Services.AddScoped<IUserRegistrationService, UserRegistrationService>();

// Register Team Calendar Service
builder.Services.AddScoped<ITeamCalendarService, TeamCalendarService>();

// ✅ Add HttpContextAccessor for session management
builder.Services.AddHttpContextAccessor();

// ✅ Add MemoryCache for user sessions
builder.Services.AddMemoryCache();

// Set the environment variable for Firebase credentials
var credentialPath = builder.Configuration["Firestore:CredentialPath"];
if (!string.IsNullOrEmpty(credentialPath) && File.Exists(credentialPath))
{
    Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialPath);
}

// Add services to the container
builder.Services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();

// In ConfigureServices method
builder.Services.AddScoped<ILeaveRepository, LeaveRepository>();

// ✅ Add Sessions
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Seed default admin user
using (var scope = app.Services.CreateScope())
{
    var firestoreService = scope.ServiceProvider.GetRequiredService<FirestoreService>();
    try
    {
        await firestoreService.CreateDefaultAdminAsync();
        Console.WriteLine("Admin seeding completed");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Admin seeding failed: {ex.Message}");
    }
}

// ✅ Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ✅ Test Firestore connection on startup
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var firestoreService = scope.ServiceProvider.GetRequiredService<FirestoreService>();
        logger.LogInformation("Firestore service initialized successfully");
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "FAILED to initialize Firestore service");
        throw;
    }
}

// ✅ Middlewares
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// ✅ Add Session middleware
app.UseSession();

// ✅ Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();