using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly SupermarketDbContext _context;

    public OrdersController(SupermarketDbContext context) => _context = context;

    [HttpPost("checkout")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        if (request.Items.Count == 0 || request.Items.Any(item => item.Quantity <= 0))
        {
            return BadRequest(new { message = "Giỏ hàng phải có sản phẩm với số lượng hợp lệ." });
        }

        var productIds = request.Items.Select(item => item.ProductId).Distinct().ToList();
        var products = await _context.Products.Where(product => productIds.Contains(product.ProductId)).ToListAsync();
        if (products.Count != productIds.Count)
        {
            return BadRequest(new { message = "Một hoặc nhiều sản phẩm không tồn tại." });
        }
        foreach (var product in products)
        {
            var requestedQuantity = request.Items.Where(item => item.ProductId == product.ProductId).Sum(item => item.Quantity);
            if (product.StockQuantity < requestedQuantity)
            {
                return Conflict(new { message = $"Không đủ tồn kho cho sản phẩm {product.ProductName}." });
            }
        }

        int? customerId = null;
        if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
        {
            var customer = await _context.Customers.SingleOrDefaultAsync(item => item.PhoneNumber == request.CustomerPhone.Trim());
            if (customer is null)
            {
                return BadRequest(new { message = "Không tìm thấy khách hàng theo số điện thoại." });
            }
            customerId = customer.CustomerId;
        }

        var order = new Order
        {
            CashierUsername = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            CustomerId = customerId
        };
        foreach (var requested in request.Items)
        {
            var product = products.Single(item => item.ProductId == requested.ProductId);
            var quantity = request.Items.Where(item => item.ProductId == product.ProductId).Sum(item => item.Quantity);
            if (order.Details.Any(detail => detail.ProductId == product.ProductId))
            {
                continue;
            }
            order.Details.Add(new OrderDetail { ProductId = product.ProductId, Quantity = quantity, UnitPrice = product.Price });
            product.StockQuantity -= quantity;
        }
        order.TotalAmount = order.Details.Sum(detail => detail.Quantity * detail.UnitPrice);
        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { order.OrderId, order.TotalAmount, order.OrderDate });
    }

    [HttpGet("summary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? date)
    {
        var selectedDate = date?.Date ?? DateTime.UtcNow.Date;
        var nextDate = selectedDate.AddDays(1);
        var orders = _context.Orders.AsNoTracking()
            .Where(order => order.OrderDate >= selectedDate && order.OrderDate < nextDate);
        var totalOrders = await orders.CountAsync();
        var totalRevenue = await orders.SumAsync(order => (decimal?)order.TotalAmount) ?? 0m;

        var bestSeller = await _context.OrderDetails.AsNoTracking()
            .Include(detail => detail.Product)
            .Where(detail => detail.Order!.OrderDate >= selectedDate && detail.Order.OrderDate < nextDate)
            .GroupBy(detail => detail.Product!.ProductName)
            .Select(group => new { Name = group.Key, Quantity = group.Sum(detail => detail.Quantity) })
            .OrderByDescending(item => item.Quantity)
            .Select(item => item.Name)
            .FirstOrDefaultAsync();

        return Ok(new { totalOrders, totalRevenue, todayRevenue = totalRevenue, bestSeller });
    }
}

public sealed class CheckoutRequest
{
    public string? CustomerPhone { get; set; }
    public List<CheckoutItemRequest> Items { get; set; } = [];
}
public sealed class CheckoutItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
