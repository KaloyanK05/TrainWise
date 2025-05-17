using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MSSQL;

var builder = WebApplication.CreateBuilder(args);

// Add services BEFORE Build
builder.Services.AddRazorPages();

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ExerciseRepository>();

builder.Services.AddScoped<SqlConnection>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrEmpty(connectionString))
        throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    return new SqlConnection(connectionString);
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

// Authentication & Authorization go AFTER UseRouting and BEFORE UseEndpoints
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
    endpoints.MapFallbackToPage("/Login");
});

app.Run();
