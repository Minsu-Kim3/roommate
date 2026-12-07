using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RoomMate.Data;
using RoomMate.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Cookie authentication
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddDbContext<RoomMateDbContext>(options =>
    options.UseSqlite("Data Source=roommate.db"));

var app = builder.Build();

// Initialize SQLite database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<RoomMateDbContext>();

    // Create database tables if they do not exist
    db.Database.EnsureCreated();

    // Update existing database schema
    DatabaseSchemaUpdater.UpdateSchema(db);

    // Add sample students only in development
    if (app.Environment.IsDevelopment())
    {
        DevSeed.AddSampleRoommates(db);
    }

    // Housing admin account is needed in every environment (FR-10)
    AdminSeed.AddAdmin(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();