using Microsoft.EntityFrameworkCore;
using Albumm.Models;
using System.IO;

var baseDir = AppContext.BaseDirectory;
var projectRoot = Path.GetFullPath(Path.Combine(baseDir, @"../../.."));

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = projectRoot,
    WebRootPath = Path.Combine(projectRoot, "wwwroot")
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

Console.WriteLine($">>> ProjectRoot: {app.Environment.ContentRootPath}");
Console.WriteLine($">>> WebRoot: {app.Environment.WebRootPath}");

app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAngular");
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Albumm API V1");
    c.RoutePrefix = "swagger";
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Album}/{action=Index}/{id?}");

app.MapControllers();

app.Run();