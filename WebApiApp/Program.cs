using Microsoft.EntityFrameworkCore;
using Data;
using Services;

var builder = WebApplication.CreateBuilder(args);

// 1. ВКЛЮЧАЕМ ПОДДЕРЖКУ КОНТРОЛЛЕРОВ (ОБЯЗАТЕЛЬНО)
builder.Services.AddControllers(); 

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Наша база данных в памяти
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("InventoryFinalDb"));

// Наш сервис бизнес-логики [cite: 63, 64]
builder.Services.AddScoped<InventoryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// 2. МАППИМ КОНТРОЛЛЕРЫ ДЛЯ HTTP ЗАПРОСОВ (ОБЯЗАТЕЛЬНО)
app.MapControllers(); 

// Автоматическое наполнение базы данных (Seed Data)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Suppliers.Any())
    {
        var testSupplier = new Domain.Supplier
        {
            Name = "Global Tech Logistics",
            Address = "123 Tbilisi St, Georgia"
        };
        context.Suppliers.Add(testSupplier);
        context.SaveChanges();

        context.Products.AddRange(
            new Domain.Product { Name = "Laptop Pro 15", Price = 1500.00m, Stock = 10, SupplierId = testSupplier.Id },
            new Domain.Product { Name = "Wireless Mouse", Price = 25.50m, Stock = 50, SupplierId = testSupplier.Id },
            new Domain.Product { Name = "Mechanical Keyboard", Price = 89.99m, Stock = 5, SupplierId = testSupplier.Id }
        );
        context.SaveChanges();
    }
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}