using EFCoreEmptyControllers.Interface;
using EFCoreEmptyControllers.Models;
using EFCoreEmptyControllers.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<BookAuthContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("data source=LAPTOP-7HL6VNO3;initial catalog=EFcore;integrated security=true;trust server certificate=true;")));
builder.Services.AddScoped<AuthorRepository>();
//builder.Services.AddScoped<IBookAuthor<Author>, AuthorRepository>();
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
