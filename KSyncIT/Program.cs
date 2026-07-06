using Microsoft.EntityFrameworkCore;
using KSyncIT.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. БД
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Сервисы
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

// 3. Автозаполнение данных (Seed)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Initialize(context);
}

// 4. Настройки
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=LoginChoice}/{id?}");

app.Run();