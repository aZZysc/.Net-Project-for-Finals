using Microsoft.AspNetCore.Mvc;
using Domain;
using Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApiApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _inventoryService;

    public InventoryController(InventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // 1. GET /api/inventory — Получить все продукты
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _inventoryService.GetProductsAsync();
        return Ok(products);
    }

    // 2. POST /api/inventory — Создать новый продукт
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
    {
        if (product == null) return BadRequest("Некорректные данные продукта.");
        
        var createdProduct = await _inventoryService.CreateProductAsync(product);
        return CreatedAtAction(nameof(GetProducts), new { id = createdProduct.Id }, createdProduct);
    }

    // 3. PUT /api/inventory/{id} — Обновить продукт по Id
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        var updated = await _inventoryService.UpdateProductAsync(id, product);
        if (!updated) return NotFound($"Продукт с Id = {id} не найден.");

        return NoContent();
    }

    // 4. DELETE /api/inventory/{id} — Удалить продукт по Id
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleted = await _inventoryService.DeleteProductAsync(id);
        if (!deleted) return NotFound($"Продукт с Id = {id} не найден.");

        return NoContent();
    }

    // 5. GET /api/inventory/above-price/{price} — Фильтрация по цене
    [HttpGet("above-price/{price}")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsAbovePrice(decimal price)
    {
        var products = await _inventoryService.GetProductsAbovePriceAsync(price);
        return Ok(products);
    }

    // ==========================================
    // НАШИ +2 ДОПОЛНИТЕЛЬНЫХ ЭНДПОИНТА ДЛЯ IN-MEMORY
    // ==========================================

    // Доп 1. GET /api/inventory/search?name=... — Поиск по имени
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Product>>> SearchProducts([FromQuery] string name)
    {
        var products = await _inventoryService.SearchProductsByNameAsync(name);
        return Ok(products);
    }

    // Доп 2. GET /api/inventory/by-supplier/{id} — Фильтр по поставщику
    [HttpGet("by-supplier/{id}")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsBySupplier(int id)
    {
        var products = await _inventoryService.GetProductsBySupplierAsync(id);
        return Ok(products);
    }
}