using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

var cultureInfo = new System.Globalization.CultureInfo("en-US");

System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Автоматично переводить усі запити зі звичайного з'єднання (HTTP) на захищене з шифруванням даних (HTTPS)
app.UseHttpsRedirection();
// Вмикає розподіл адрес: програма перевіряє посилання у браузері та визначає, яка частина коду має його обробити
app.UseRouting();
// Підключає перевірку прав доступу, щоб закриті сторінки бачили лише ті користувачі, яким це дозволено
app.UseAuthorization();
// Налаштовує передачу та тимчасове збереження у пам'яті браузера незмінних файлів (картинок, стилів CSS та скриптів JS)
app.MapStaticAssets();
// Підключає вебсторінки проєкту (Razor Pages) і прив'язує до них потрібні картинки, стилі та скрипти
app.MapRazorPages()
   .WithStaticAssets();
// Створює окрему тестову адресу /ping, при відкритті якої сервер виводить повідомлення для перевірки роботи сайту
app.MapGet("/ping", () => "Pong! Ресторан Смакота працює.");
// Запускає вебсервер і починає прийом запитів від користувачів
app.Run();
