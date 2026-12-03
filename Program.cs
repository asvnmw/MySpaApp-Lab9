using Microsoft.EntityFrameworkCore;
using MySpaApp.Components;
using MySpaApp.Services;
using MySpaApp.Hubs;
using MySpaApp;

var builder = WebApplication.CreateBuilder(args);

// 1. НАСТРОЙКА БАЗЫ ДАННЫХ
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION")
    ?? "Host=localhost;Port=5432;Database=appdb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. РЕГИСТРАЦИЯ СЕРВИСОВ BLAZOR
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<ITrainerService, TrainerService>();

// 3. РЕГИСТРАЦИЯ SIGNALR
builder.Services.AddSignalR();

// 4. РЕГИСТРАЦИЯ RABBITMQ (Лабораторная 13)
builder.Services.AddSingleton<MessagePublisher>();
builder.Services.AddHostedService<RabbitMqConsumerService>();

var app = builder.Build();

// 5. АВТОМАТИЧЕСКОЕ СОЗДАНИЕ БАЗЫ ДАННЫХ
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// 6. ЭНДПОИНТ ДЛЯ ПРОВЕРКИ БАЗЫ ДАННЫХ (Лабораторная 11)
app.MapGet("/items", async (AppDbContext db) => await db.Items.ToListAsync());

// 7. МАРШРУТ ДЛЯ SIGNALR (Лабораторная 10)
app.MapHub<TrainerHub>("/trainerhub");

// 8. ЭНДПОИНТ ДЛЯ ОТПРАВКИ СООБЩЕНИЙ В RABBITMQ (Лабораторная 13)
app.MapPost("/send", async (MessagePublisher publisher, string text) =>
{
    await publisher.PublishAsync(text);
    return Results.Ok($"Сообщение отправлено: {text}");
});

app.Run();
