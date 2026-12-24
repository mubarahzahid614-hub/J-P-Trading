using JPTrading.Api.Data;
using JPTrading.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db) => _db = db;

    [HttpGet("stats")]
    public async Task<ActionResult<StatsDto>> Stats() => Ok(new StatsDto
    {
        TotalVehicles = await _db.Vehicles.CountAsync(),
        AvailableVehicles = await _db.Vehicles.CountAsync(v => v.Status == "Available"),
        TotalOrders = await _db.Orders.CountAsync(),
        NewRequests = await _db.Orders.CountAsync(o => o.Status == "Requested"),
        Buyers = await _db.Users.CountAsync(u => u.Role == "Buyer"),
        OpenInquiries = await _db.Inquiries.CountAsync(i => i.Reply == "")
    });

    [HttpGet("users")]
    public async Task<ActionResult<List<UserListItemDto>>> Users()
    {
        var items = await _db.Users.AsNoTracking()
            .Where(u => u.Role == "Buyer")
            .OrderBy(u => u.FullName)
            .Select(u => new UserListItemDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Country = u.Country,
                OrderCount = _db.Orders.Count(o => o.BuyerId == u.Id)
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpDelete("users/{id:int}")]
    public async Task<IActionResult> RemoveUser(int id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.Role == "Buyer");
        if (user == null) return NotFound(new { message = "Buyer not found." });

        if (await _db.Orders.AnyAsync(o => o.BuyerId == id))
            return Conflict(new { message = "This buyer has orders, so the account cannot be removed." });

        _db.Notifications.RemoveRange(_db.Notifications.Where(n => n.UserId == id));
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}