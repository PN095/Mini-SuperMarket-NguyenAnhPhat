using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public class ProductsController : ControllerBase
{
    private readonly SupermarketDbContext _context;

    public ProductsController(SupermarketDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId, [FromQuery] string? barcode)
    {
        var query = _context.Products.AsNoTracking().Include(product => product.Category).AsQueryable();
        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
        }
        if (!string.IsNullOrWhiteSpace(barcode))
        {
            query = query.Where(product => product.Barcode.Contains(barcode));
        }

        return Ok(await query.OrderBy(product => product.ProductName)
            .Select(product => new ProductResponse(product.ProductId, product.Barcode, product.ProductName,
                product.Price, product.StockQuantity, product.CategoryId, product.Category!.CategoryName))
            .ToListAsync());
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var product = await _context.Products.AsNoTracking()
            .Where(item => item.Barcode == barcode)
            .Select(item => new ProductResponse(item.ProductId, item.Barcode, item.ProductName,
                item.Price, item.StockQuantity, item.CategoryId, item.Category!.CategoryName))
            .FirstOrDefaultAsync();
        return product is null ? NotFound(new { message = "Không tìm thấy sản phẩm theo mã vạch." }) : Ok(product);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products.AsNoTracking().Include(item => item.Category)
            .Where(item => item.ProductId == id)
            .Select(item => new ProductResponse(item.ProductId, item.Barcode, item.ProductName,
                item.Price, item.StockQuantity, item.CategoryId, item.Category!.CategoryName))
            .FirstOrDefaultAsync();
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid || product.Price < 0 || product.StockQuantity < 0)
        {
            return BadRequest(ModelState);
        }
        if (!await _context.Categories.AnyAsync(category => category.CategoryId == product.CategoryId))
        {
            return BadRequest(new { message = "Danh mục sản phẩm không tồn tại." });
        }
        if (await _context.Products.AnyAsync(item => item.Barcode == product.Barcode))
        {
            return Conflict(new { message = "Mã vạch đã tồn tại." });
        }

        product.ProductId = 0;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Product request)
    {
        if (!ModelState.IsValid || request.Price < 0 || request.StockQuantity < 0)
        {
            return BadRequest(ModelState);
        }
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        if (!await _context.Categories.AnyAsync(category => category.CategoryId == request.CategoryId))
        {
            return BadRequest(new { message = "Danh mục sản phẩm không tồn tại." });
        }
        if (await _context.Products.AnyAsync(item => item.ProductId != id && item.Barcode == request.Barcode))
        {
            return Conflict(new { message = "Mã vạch đã tồn tại." });
        }

        product.Barcode = request.Barcode;
        product.ProductName = request.ProductName;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.CategoryId = request.CategoryId;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        if (await _context.OrderDetails.AnyAsync(detail => detail.ProductId == id))
        {
            return Conflict(new { message = "Không thể xóa sản phẩm đã có trong hóa đơn." });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public sealed record ProductResponse(int ProductId, string Barcode, string ProductName,
    decimal Price, int StockQuantity, int CategoryId, string CategoryName);
