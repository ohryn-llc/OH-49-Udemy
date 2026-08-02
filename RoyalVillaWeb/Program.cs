using RoyalVilla.DTO;
using RoyalVillaWeb.Services;
using RoyalVillaWeb.Services.IServices;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(option =>
{
    option.IdleTimeout = TimeSpan.FromMinutes(30);
    option.Cookie.HttpOnly = true;
    option.Cookie.IsEssential = true;
});
builder.Services.AddAutoMapper(o =>
{

    o.CreateMap<VillaDTO, VillaCreateDTO>().ReverseMap(); //will map from Villa to VillaCreateDTO. ReverseMap() will map from VillaCreateDTO to Villa and vice versa
    o.CreateMap<VillaUpdateDTO, VillaDTO>().ReverseMap();
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
        options.LoginPath= "/auth/login";//overrides dault paths
        options.AccessDeniedPath= "/auth/accessdenied"; 
    });

builder.Services.AddHttpClient("RoyalVillaAPI" ,c =>
{
    var villaAPIUrl = builder.Configuration.GetValue<string>("ServiceUrls:VillaAPI")
;
    c.BaseAddress = new Uri(villaAPIUrl);//will append after the base address
    c.DefaultRequestHeaders.Add("Accept", "application/json");   

});

builder.Services.AddScoped<IVillaService, VillaService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
