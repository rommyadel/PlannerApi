using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PlannerApi.Data;
using PlannerApi.Models;


namespace Program.cs
{
    var builder = WebApplication.CreateBuilder(args);

    //EF core (Configure SQL Server)
    builder.Services.AddDbContext<PlannerDBContext>(Options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    //Add ASP.NET Core Identity (with your PlannerUser)
    builder.Services.AddIdentity<PlannerUser, IdentityRole>(options =>
    
    {
        // loosen password rules while developing (optional)
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireDigit = false;        
    })

    .AddEntityFrameworkStores<PlannerDBContext>()
    .AddDefaultTokenProviders();


}