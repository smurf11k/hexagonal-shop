using HexagonalShop.Application.Commands;
using HexagonalShop.Application.Handlers;
using HexagonalShop.Application.Queries;
using HexagonalShop.Domain.Interfaces;
using HexagonalShop.Infrastructure.Proxy;
using HexagonalShop.Infrastructure.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

// ─── DI Setup ────────────────────────────────────────────────────────────────
var services = new ServiceCollection();

services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateProductCommandHandler).Assembly));

// Switch between InMemory and Database by changing this line:
services.AddSingleton<IProductRepository, InMemoryProductRepository>();
// services.AddSingleton<IProductRepository, DatabaseProductRepository>();

services.AddHttpClient<IProductProxy, FakeStoreProductProxy>();

var provider = services.BuildServiceProvider();
var mediator = provider.GetRequiredService<IMediator>();

Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║     HexagonalShop — CQRS + MediatR       ║");
Console.WriteLine("╚══════════════════════════════════════════╝\n");

Console.WriteLine("── Додавання продуктів ──");
var id1 = await mediator.Send(new CreateProductCommand("Laptop Pro", 29999.99m, "https://example.com/laptop.jpg"));
var id2 = await mediator.Send(new CreateProductCommand("Wireless Mouse", 599.00m, "https://example.com/mouse.jpg"));
var id3 = await mediator.Send(new CreateProductCommand("Mechanical Keyboard", 1499.00m, "https://example.com/keyboard.jpg"));
Console.WriteLine($"✓ Створено продукти з ID: {id1}, {id2}, {id3}\n");

Console.WriteLine("── Усі продукти ──");
var allProducts = await mediator.Send(new GetAllProductsQuery());
foreach (var p in allProducts)
    Console.WriteLine($"  [{p.Id}] {p.Name,-30} ${p.Price,10:F2}  {p.Photo}");
Console.WriteLine();

Console.WriteLine("── Пошук за назвою \"mouse\" ──");
var found = await mediator.Send(new SearchProductsByNameQuery("mouse"));
foreach (var p in found)
    Console.WriteLine($"  [{p.Id}] {p.Name} — ${p.Price:F2}");
Console.WriteLine();

Console.WriteLine($"── Видалення продукту ID={id2} ──");
var deleted = await mediator.Send(new DeleteProductCommand(id2));
Console.WriteLine($"  Результат: {(deleted ? "Видалено ✓" : "Не знайдено ✗")}\n");

Console.WriteLine("── Продукти після видалення ──");
allProducts = await mediator.Send(new GetAllProductsQuery());
foreach (var p in allProducts)
    Console.WriteLine($"  [{p.Id}] {p.Name,-30} ${p.Price,10:F2}");
Console.WriteLine();

Console.WriteLine("── Завантаження з зовнішнього API (fakestoreapi.com) ──");
var proxy = provider.GetRequiredService<IProductProxy>();
var external = (await proxy.FetchProductsFromExternalApiAsync()).Take(3).ToList();
if (external.Any())
{
    foreach (var p in external)
        Console.WriteLine($"  [{p.Id}] {p.Name[..Math.Min(40, p.Name.Length)],40} ${p.Price,8:F2}");
}
else
{
    Console.WriteLine("  (зовнішній API недоступний)");
}

Console.WriteLine("\nГотово!");
