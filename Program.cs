using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers with views
builder.Services.AddControllersWithViews();

// In-memory cache backing store required for HttpContext.Session
builder.Services.AddDistributedMemoryCache();

// Configure server-side session management for role-based authentication
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // 60-minute session lifetime
    options.Cookie.HttpOnly = true;                 // Protect session cookie against client-side script access
    options.Cookie.IsEssential = true;             // Mark essential for GDPR compliance
});

// Configure EF Core with SQL Server using the connection string from appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request processing pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// UseSession must appear after UseRouting and before UseAuthorization / endpoints
app.UseSession();
app.UseAuthorization();

// Default route directs unauthenticated users to the Login action of AccountController
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();