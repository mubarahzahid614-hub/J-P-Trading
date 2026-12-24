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
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotificationsController(AppDbContext db) => _db = db;

    [HttpGet("mine")]
    public async Task<ActionResult<List<NotificationDto>>> Mine()
    {
        var userId = User.GetUserId();
        var items = await _db.Notifications.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(items.Select(n => new NotificationDto
        {
            Id = n.Id,
            Title = n.Title,
            Message = n.Message,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        }).ToList());
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount()
    {
        var userId = User.GetUserId();
        var count = await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
        return Ok(new { count });
    }

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var userId = User.GetUserId();
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (n == null) return NotFound();

        n.IsRead = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        var userId = User.GetUserId();
        var items = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in items) n.IsRead = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("send")]
    public async Task<IActionResult> Send(SendNotificationRequest req)
    {
        List<int> ids;

        if (req.Target.Trim().ToLower() == "all")
        {
            ids = await _db.Users.Where(u => u.Role == "Buyer").Select(u => u.Id).ToListAsync();
        }
        else
        {
            var email = req.Target.Trim().ToLowerInvariant();
            var id = await _db.Users.Where(u => u.Role == "Buyer" && u.Email == email)
                .Select(u => (int?)u.Id).FirstOrDefaultAsync();

            if (id == null) return NotFound(new { message = "Buyer not found." });
            ids = new List<int> { id.Value };
        }

        foreach (var uid in ids)
            _db.Notifications.Add(new Notification { UserId = uid, Title = req.Title.Trim(), Message = req.Message.Trim() });

        await _db.SaveChangesAsync();
        return Ok(new { sent = ids.Count });
    }
}