using Microsoft.EntityFrameworkCore;
using MvcParcialAWSJor.Data;
using MvcParcialAWSJor.Helpers;
using MvcParcialAWSJor.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
string connectionString = await HelperSecretsManager.GetStringConnectionAsync();
builder.Services.AddDbContext<ZapatillasDbContext>(options =>
    options.UseMySQL(connectionString));
builder.Services.AddTransient<RepositoryZapatillas>();


string bucketName = await HelperSecretsManager.GetBucketNameAsync();
builder.Services.AddScoped(sp => new HelperS3(bucketName));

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
