using Microsoft.EntityFrameworkCore;
using Data;
using Domain;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services;

public class InventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    // 1. GET /api/inventory — Получить все продукты с их поставщиками
    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Supplier)
            .ToListAsync();
    }

    // 2. POST /api/inventory — Создать новый продукт
    public async Task<Product> CreateProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    // 3. PUT /api/inventory/{id} — Обновить продукт
    public async Task<bool> UpdateProductAsync(int id, Product updatedProduct)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.Name = updatedProduct.Name;
        product.Price = updatedProduct.Price;
        product.Stock = updatedProduct.Stock;
        product.SupplierId = updatedProduct.SupplierId;

        await _context.SaveChangesAsync();
        return true;
    }

    // 4. DELETE /api/inventory/{id} — Удалить продукт
    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    // 5. GET /api/inventory/above-price/{price} — Фильтрация по цене
    public async Task<IEnumerable<Product>> GetProductsAbovePriceAsync(decimal price)
    {
        return await _context.Products
            .Include(p => p.Supplier)
            .Where(p => p.Price > price)
            .ToListAsync();
    }

    // ==========================================
    // ДОПОЛНИТЕЛЬНЫЕ ЭНДПОИНТЫ ДЛЯ IN-MEMORY РЕЖИМА
    // ==========================================

    // Доп. 1: Поиск по имени (проверяет, содержит ли имя строку)
    public async Task<IEnumerable<Product>> SearchProductsByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return await GetProductsAsync();

        return await _context.Products
            .Include(p => p.Supplier)
            .Where(p => p.Name.Contains(name))
            .ToListAsync();
    }

    // Доп. 2: Получить продукты конкретного поставщика
    public async Task<IEnumerable<Product>> GetProductsBySupplierAsync(int supplierId)
    {
        return await _context.Products
            .Include(p => p.Supplier)
            .Where(p => p.SupplierId == supplierId)
            .ToListAsync();
    }
}