using WEB_KALININA_253551.Extensions;
using WEB_KALININA_253551.Services;
using WEB_KALININA_253551.UI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.RegisterCustomServices();

builder.Services.AddControllersWithViews();

var apiSettings = builder.Configuration.GetSection("ApiSettings");
var baseAddress = apiSettings["BaseAddress"];

builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(opt =>
{
    opt.BaseAddress = new Uri(baseAddress);
});

builder.Services.AddRazorPages();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddHttpClient<IFileService, ApiFileService>(opt =>
{
    opt.BaseAddress = new Uri(builder.Configuration["BaseAddress"]);
});

var app = builder.Build();

app.MapRazorPages();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
