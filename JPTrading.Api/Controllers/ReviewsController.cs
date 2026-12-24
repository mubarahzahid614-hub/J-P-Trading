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
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db) => _db = db;

    [Authorize(Roles = "Buyer")]
    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(CreateReviewRequest req)
    {
        var userId = User.GetUserId();

        var order = await _db.Orders.Include(o => o.Vehicle)
            .FirstOrDefaultAsync(o => o.Id == req.OrderId && o.BuyerId == userId);

        if (order == null) return NotFound(new { message = "Order not found." });
        if (order.Status != "Delivered")
            return BadRequest(new { message = "You can review a vehicle after it is delivered." });

        var title = order.Vehicle?.Title() ?? "Vehicle";

        if (await _db.Reviews.AnyAsync(r => r.UserId == userId && r.VehicleTitle == title))
            return Conflict(new { message = "You already reviewed this vehicle." });

        var user = await _db.Users.FindAsync(userId);

        var review = new Review
        {
            UserId = userId,
            User = user,
            VehicleTitle = title,
            Rating = req.Rating,
            Comment = req.Comment.Trim()
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        return Ok(ToDto(review));
    }

    [Authorize(Roles = "Buyer")]
    [HttpGet("mine")]
    public async Task<ActionResult<List<ReviewDto>>> Mine()
    {
        var userId = User.GetUserId();
        var items = await _db.Reviews.AsNoTracking().Include(r => r.User)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(items.Select(ToDto).ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<List<ReviewDto>>> All()
    {
        var items = await _db.Reviews.AsNoTracking().Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(items.Select(ToDto).ToList());
    }

    private static ReviewDto ToDto(Review r) => new()
    {
        Id = r.Id,
        BuyerName = r.User?.FullName ?? "",
        VehicleTitle = r.VehicleTitle,
        Rating = r.Rating,
        Comment = r.Comment,
        CreatedAt = r.CreatedAt
    };
}