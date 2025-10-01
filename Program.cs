using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TestApp.DBContex;
using TestApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DbConnection");

builder.Services.AddDbContext<ClinicContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddTransient<IMedicine, MedicineRepo>();
builder.Services.AddTransient<IDoctor, DoctorRepo>();
builder.Services.AddTransient<IPatient, PatientRepo>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)

    .AddCookie(options =>

    {

        options.LoginPath = "/Home/Login"; // Path to the login page 

        options.LogoutPath = "/Home/Logout"; // Path for logout 

        options.AccessDeniedPath = "/Home/Login"; // Path for access denied 

    });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
