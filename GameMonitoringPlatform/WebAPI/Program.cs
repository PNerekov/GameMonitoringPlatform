using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;
using WebAPI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GamePlatformDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("gpdb")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<WebAPI.Services.LogService>();
builder.Services.Configure<WebAPI.Services.SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddSingleton<WebAPI.Services.EmailService>();
builder.Services.AddAutoMapper(typeof(WebAPI.Mapping.MappingProfile));


var jwt = builder.Configuration.GetSection("Jwt");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)
            ),
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name

        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseRouting();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GamePlatformDbContext>();

    // Ensure roles
    var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
    var userRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "User");
    if (adminRole == null) { adminRole = new Role { Name = "Admin" }; db.Roles.Add(adminRole); }
    if (userRole == null) { userRole = new Role { Name = "User" }; db.Roles.Add(userRole); }
    await db.SaveChangesAsync();

    // Ensure an Admin account
    var admin = await db.Gamers.FirstOrDefaultAsync(g => g.Username == "AdminUser");
    if (admin != null && admin.RoleId != adminRole.Id)
    {
        admin.RoleId = adminRole.Id;
        await db.SaveChangesAsync();
    }

    var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var log = scope.ServiceProvider.GetRequiredService<WebAPI.Services.LogService>();
    await DbSeeder.SeedAsync(db, cfg, log);
}

app.Run();
