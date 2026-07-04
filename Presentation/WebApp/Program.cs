using Application;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Services;
using Domain.ValueObjects;
using Infrastructure.Data;
using Infrastructure.Identity;
using Infrastructure.Shared;
using Microsoft.EntityFrameworkCore;
using Shared.ExternalServices;


var builder = WebApplication.CreateBuilder(args);

// Habilitar el acceso al HttpContext desde los servicios
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSession(opt =>
{
    opt.IdleTimeout = TimeSpan.FromMinutes(15);
    opt.Cookie.HttpOnly = true;
});

builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

builder.Services.AddApplicationLayer();
builder.Services.AddIdentityLayerIocForWenApp(builder.Configuration);
builder.Services.AddPersistenceLayerIocForWenApp(builder.Configuration);
builder.Services.AddSharedLayerIoc(builder.Configuration);
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AuthProfile).Assembly);
});

builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



var app = builder.Build();

//Seeds
await app.Services.RunIdentitySeedAsync();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseSession();
app.UseAuthorization();

// PERMITIR SERVIR ARCHIVOS ESTÁTICOS
app.UseStaticFiles();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
