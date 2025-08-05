using CarBrandEX.Database;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var scon = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContextPool<Context>(options => options.UseSqlServer(scon));

var app = builder.Build();
app.UseStaticFiles();
app.MapDefaultControllerRoute();
app.Run();
