using Microsoft.AspNetCore.Authentication.Cookies;
using WebApp.Services.ApiClients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
        options.LogoutPath = "/User/Logout";
        options.AccessDeniedPath = "/User/Forbidden";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

builder.Services.AddAuthorization();

var apiBase = builder.Configuration["WebApi:BaseUrl"] ?? "http://localhost:5233";

builder.Services.AddHttpClient<IGamesApiClient, GamesApiClient>(c => c.BaseAddress = new Uri(apiBase));
builder.Services.AddHttpClient<IGenresApiClient, GenresApiClient>(c => c.BaseAddress = new Uri(apiBase));
builder.Services.AddHttpClient<IGameTypesApiClient, GameTypesApiClient>(c => c.BaseAddress = new Uri(apiBase));
builder.Services.AddHttpClient<IAuthApiClient, AuthApiClient>(c => c.BaseAddress = new Uri(apiBase));
builder.Services.AddHttpClient<IReviewsApiClient, ReviewsApiClient>(c => c.BaseAddress = new Uri(apiBase));
builder.Services.AddHttpClient<IUsersApiClient, UsersApiClient>(c => c.BaseAddress = new Uri(apiBase));
builder.Services.AddHttpClient<IGenresApiClient, GenresApiClient>(c =>c.BaseAddress = new Uri(builder.Configuration["WebApi:BaseUrl"]!));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
