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
public class InquiriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public InquiriesController(AppDbContext db) => _db = db;

    [Authorize(Roles = "Buyer")]
    [HttpPost]
    public async Task<ActionResult<InquiryDto>> Create(CreateInquiryRequest req)
    {
        var userId = User.GetUserId();
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var inquiry = new Inquiry
        {
            UserId = userId,
            User = user,
            Subject = req.Subject.Trim(),
            Message = req.Message.Trim()
        };

        _db.Inquiries.Add(inquiry);
        await _db.SaveChangesAsync();
        return Ok(ToDto(inquiry));
    }

    [Authorize(Roles = "Buyer")]
    [HttpGet("mine")]
    public async Task<ActionResult<List<InquiryDto>>> Mine()
    {
        var userId = User.GetUserId();
        var items = await _db.Inquiries.AsNoTracking().Include(i => i.User)
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(items.Select(ToDto).ToList());
    }

    // Admin: unanswered first
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<List<InquiryDto>>> All()
    {
        var items = await _db.Inquiries.AsNoTracking().Include(i => i.User)
            .OrderBy(i => i.Reply == "" ? 0 : 1)
            .ThenByDescending(i => i.CreatedAt)
            .ToListAsync();

        return Ok(items.Select(ToDto).ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/reply")]
    public async Task<IActionResult> Reply(int id, ReplyRequest req)
    {
        var inquiry = await _db.Inquiries.FirstOrDefaultAsync(i => i.Id == id);
        if (inquiry == null) return NotFound(new { message = "Inquiry not found." });

        inquiry.Reply = req.Reply.Trim();

        _db.Notifications.Add(new Notification
        {
            UserId = inquiry.UserId,
            Title = "Reply to your inquiry",
            Message = $"We replied to: {inquiry.Subject}"
        });

        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static InquiryDto ToDto(Inquiry i) => new()
    {
        Id = i.Id,
        BuyerName = i.User?.FullName ?? "",
        BuyerEmail = i.User?.Email ?? "",
        Subject = i.Subject,
        Message = i.Message,
        Reply = i.Reply,
        CreatedAt = i.CreatedAt
    };
}