using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Pages support
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

builder.Services.AddScoped(_ =>
{
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new SqlConnection(connectionString);
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Map Razor Pages and configure endpoints
app.UseEndpoints(endpoints =>
{
    // Ensure Razor Pages are mapped
    endpoints.MapRazorPages();

    // Redirect to Login page if no route is found
    endpoints.MapFallbackToPage("/Login");
});

app.Run();
