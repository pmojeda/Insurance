using Insurance.Web.Extensions;
using Insurance.Web.Infrastructure.Auth;
// Punto de entrada del cliente MVC: solo UI y llamadas HTTP al backend (sin negocio ni persistencia local).
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
  options.IdleTimeout = TimeSpan.FromHours(2);
  options.Cookie.HttpOnly = true;
  options.Cookie.IsEssential = true;
});

builder.Services
  .AddAuthentication(AuthConstants.CookieScheme)
  .AddCookie(AuthConstants.CookieScheme, options =>
  {
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
  });

builder.Services.AddAuthorization();
builder.Services.AddInsuranceApiClient(builder.Configuration);
builder.Services.AddScoped<ValidSessionTokenFilter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
