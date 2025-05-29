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


builder.Services.AddScoped<SqlConnection>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrEmpty(connectionString))
        throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    return new SqlConnection(connectionString);
});

// Add session services
builder.Services.AddDistributedMemoryCache(); // In-memory cache for session storage
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add Authentication BEFORE Build
builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.LoginPath = "/Login";
        options.Cookie.Name = "TrainWiseAuthCookie";
    });

var app = builder.Build();

// Configure middleware AFTER Build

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

// Add Session Middleware BEFORE Authentication and Authorization
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
    endpoints.MapFallbackToPage("/Login");
});

app.Run();

