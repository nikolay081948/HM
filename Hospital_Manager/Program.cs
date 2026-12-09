using Data_Hospital_Manager;
using Microsoft.EntityFrameworkCore;
using Business.Services;
using Business.Interfaces;
using Data_Hospital_Manager.Entities;
using Microsoft.AspNetCore.Identity;
using Data_Hospital_Manager.Configurations;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<HospitalDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IHospitalService, HospitalService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())

{

    var services = scope.ServiceProvider;



    var roleManager = services

        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();



    var userManager = services

        .GetRequiredService<UserManager<User>>();



    await IdentitySeeder.SeedRolesAsync(roleManager);



    await IdentitySeeder.SeedAdminAsync(

        userManager, app.Configuration["Admin:Password"]!);

}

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hospital}/{action=Index}/{id?}");

app.Run();
