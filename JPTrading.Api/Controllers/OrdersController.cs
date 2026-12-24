using JPTrading.Api.Data;
using JPTrading.Api.Dtos;
using JPTrading.Api.Models;
using JPTrading.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private static readonly string[] Steps =
    {
        "Requested", "Confirmed", "Payment Received", "Purchased in Japan",
        "Shipped", "Arrived at Port", "Delivered"
    };

    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db) => _db = db;

    [Authorize(Roles = "Buyer")]
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest req)
    {
        var userId = User.GetUserId();
        var buyer = await _db.Users.FindAsync(userId);
        if (buyer == null) return Unauthorized();

        var vehicle = await _db.Vehicles.FindAsync(req.VehicleId);
        if (vehicle == null) return NotFound(new { message = "Vehicle not found." });
        if (vehicle.Status != "Available")
            return Conflict(new { message = "This vehicle is not available." });

        var country = await _db.Countries.FirstOrDefaultAsync(c => c.Name == req.Country);
        if (country == null) return BadRequest(new { message = "Unknown country." });

        // The server works out the price, the client cannot change it
        var converted = Math.Round(vehicle.PriceJpy * country.RatePerJpy, 0);
        var duty = Math.Round(converted * country.DutyPercent / 100m, 0);

        var order = new Order
        {
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            BuyerId = userId,
            Buyer = buyer,
            PriceJpy = vehicle.PriceJpy,
            Country = country.Name,
            Currency = country.Currency,
            TotalLocal = (long)(converted + duty),
            Status = "Requested"
        };

        vehicle.Status = "Reserved";
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _db.Notifications.Add(new Notification
        {
            UserId = userId,
            Title = $"Order #{order.Id} received",
            Message = $"Your request for {vehicle.Title()} was submitted. We will confirm it soon."
        });
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, ToDto(order));
    }

    [Authorize(Roles = "Buyer")]
    [HttpGet("mine")]
    public async Task<ActionResult<List<OrderDto>>> Mine()
    {
        var userId = User.GetUserId();
        var orders = await _db.Orders.AsNoTracking()
            .Include(o => o.Vehicle).Include(o => o.Buyer)
            .Where(o => o.BuyerId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders.Select(ToDto).ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> All([FromQuery] string? status)
    {
        var q = _db.Orders.AsNoTracking()
            .Include(o => o.Vehicle).Include(o => o.Buyer).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(o => o.Status == status);

        var orders = await q.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return Ok(orders.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetOne(int id)
    {
        var order = await _db.Orders.AsNoTracking()
            .Include(o => o.Vehicle).Include(o => o.Buyer)
            .FirstOrDefaultAsync(o => o.Id == id);

        // A buyer can only see their own orders
        if (order == null || (!User.IsInRole("Admin") && order.BuyerId != User.GetUserId()))
            return NotFound(new { message = "Order not found." });

        return Ok(ToDto(order));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, OrderStatusRequest req)
    {
        if (!Steps.Contains(req.Status))
            return BadRequest(new { message = "Unknown status." });

        var order = await _db.Orders.Include(o => o.Vehicle).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound(new { message = "Order not found." });
        if (order.Status == req.Status) return NoContent();

        order.Status = req.Status;
        if (req.Status == "Delivered" && order.Vehicle != null)
            order.Vehicle.Status = "Sold";

        _db.Notifications.Add(new Notification
        {
            UserId = order.BuyerId,
            Title = $"Order #{order.Id} update",
            Message = $"Your order for {order.Vehicle?.Title() ?? "your vehicle"} is now: {req.Status}."
        });

        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static OrderDto ToDto(Order o) => new()
    {
        Id = o.Id,
        VehicleId = o.VehicleId,
        VehicleTitle = o.Vehicle?.Title() ?? "",
        BuyerId = o.BuyerId,
        BuyerName = o.Buyer?.FullName ?? "",
        BuyerEmail = o.Buyer?.Email ?? "",
        PriceJpy = o.PriceJpy,
        Country = o.Country,
        Currency = o.Currency,
        TotalLocal = o.TotalLocal,
        Status = o.Status,
        CreatedAt = o.CreatedAt
    };
}