using Interfaces;
using Managers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MSSQL;
using RepositoryInterfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. Load configuration JSON files FIRST
builder.Configuration
    .AddJsonFile("ErrorMessages.json", optional: false, reloadOnChange: true)
    .AddJsonFile("AppConstants.json", optional: false, reloadOnChange: true);

// 2. Load static config classes with the loaded configuration
AppMessages.LoadErrorMessages(builder.Configuration);
AppConstants.LoadAll(builder.Configuration);

// 3. Register services and repositories
builder.Services.AddRazorPages();

// --- Repositories ---
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();
builder.Services.AddScoped<IExerciseMuscleRepository, ExerciseMuscleRepository>();
builder.Services.AddScoped<IMuscleRepository, MuscleRepository>();

// --- Managers ---
builder.Services.AddScoped<IUserManager, UserManager>();
builder.Services.AddScoped<IExerciseManager, ExerciseManager>();
builder.Services.AddScoped<IScheduleManager, ScheduleManager>();
builder.Services.AddScoped<IExerciseMuscleManager, ExerciseMuscleManager>();
builder.Services.AddScoped<IMuscleManager, MuscleManager>();
builder.Services.AddScoped<WorkoutLogsManager>();
builder.Services.AddScoped<ScheduleExerciseManager>();

// 4. Register connection string as a scoped string service
builder.Services.AddScoped<string>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrEmpty(connectionString))
        throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    return connectionString;
});

// 5. Add session services
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 6. Configure Authentication
builder.Services.AddAuthentication(AppConstants.Auth["CookieScheme"])
    .AddCookie(AppConstants.Auth["CookieScheme"], options =>
    {
        options.LoginPath = AppConstants.Pages["Login"];
        options.Cookie.Name = "TrainWiseAuthCookie";
    });

var app = builder.Build();

// 7. Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session must come before authentication and authorization
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// 8. Map endpoints
app.MapRazorPages();
app.MapFallbackToPage(AppConstants.Pages["Login"]);

app.Run();

