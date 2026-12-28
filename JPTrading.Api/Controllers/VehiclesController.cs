using JPTrading.Api.Data;
using JPTrading.Api.Dtos;
using JPTrading.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private static readonly string[] Statuses = { "Available", "Reserved", "Sold" };

    private static bool IsValidImage(string? url) =>
        string.IsNullOrEmpty(url) || (url.StartsWith("/uploads/") && !url.Contains(".."));

    private readonly AppDbContext _db;

    public VehiclesController(AppDbContext db) => _db = db;

    // Public: list with optional search, filters and sorting
    [HttpGet]
    public async Task<ActionResult<List<VehicleDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? make,
        [FromQuery] string? bodyType,
        [FromQuery] long? maxPrice,
        [FromQuery] string? sort)
    {
        var q = _db.Vehicles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            foreach (var word in search.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var w = word;
                q = q.Where(v => v.Make.ToLower().Contains(w)
                              || v.Model.ToLower().Contains(w)
                              || v.Year.ToString().Contains(w));
            }
        }

        if (!string.IsNullOrWhiteSpace(make)) q = q.Where(v => v.Make == make);
        if (!string.IsNullOrWhiteSpace(bodyType)) q = q.Where(v => v.BodyType == bodyType);
        if (maxPrice is > 0) q = q.Where(v => v.PriceJpy <= maxPrice);

        q = sort switch
        {
            "low" => q.OrderBy(v => v.PriceJpy),
            "high" => q.OrderByDescending(v => v.PriceJpy),
            _ => q.OrderByDescending(v => v.Year).ThenBy(v => v.Id)
        };

        var items = await q.ToListAsync();
        return Ok(items.Select(v => ToDto(v, false)).ToList());
    }

    // Public: one vehicle with its auction sheet notes
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VehicleDto>> GetOne(int id)
    {
        var v = await _db.Vehicles.AsNoTracking()
            .Include(x => x.Notes)
            .FirstOrDefaultAsync(x => x.Id == id);

        return v == null ? NotFound(new { message = "Vehicle not found." }) : Ok(ToDto(v, true));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<VehicleDto>> Create(VehicleRequest req)
    {
        if (!IsValidImage(req.ImageUrl))
            return BadRequest(new { message = "Invalid image address." });

        if (!Statuses.Contains(req.Status))
            return BadRequest(new { message = "Status must be Available, Reserved or Sold." });

        var v = new Vehicle();
        Apply(v, req);
        _db.Vehicles.Add(v);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = v.Id }, ToDto(v, true));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<VehicleDto>> Update(int id, VehicleRequest req)
    {
        if (!IsValidImage(req.ImageUrl))
            return BadRequest(new { message = "Invalid image address." });

        if (!Statuses.Contains(req.Status))
            return BadRequest(new { message = "Status must be Available, Reserved or Sold." });

        var v = await _db.Vehicles.Include(x => x.Notes).FirstOrDefaultAsync(x => x.Id == id);
        if (v == null) return NotFound(new { message = "Vehicle not found." });

        _db.SheetNotes.RemoveRange(v.Notes);
        Apply(v, req);
        await _db.SaveChangesAsync();

        return Ok(ToDto(v, true));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, StatusRequest req)
    {
        if (!Statuses.Contains(req.Status))
            return BadRequest(new { message = "Status must be Available, Reserved or Sold." });

        var v = await _db.Vehicles.FindAsync(id);
        if (v == null) return NotFound(new { message = "Vehicle not found." });

        v.Status = req.Status;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var v = await _db.Vehicles.FindAsync(id);
        if (v == null) return NotFound(new { message = "Vehicle not found." });

        if (await _db.Orders.AnyAsync(o => o.VehicleId == id))
            return Conflict(new { message = "This vehicle has orders, so it cannot be deleted. Mark it as Sold instead." });

        _db.Vehicles.Remove(v);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static void Apply(Vehicle v, VehicleRequest r)
    {
        v.Make = r.Make.Trim();
        v.Model = r.Model.Trim();
        v.Year = r.Year;
        v.Mileage = r.Mileage;
        v.PriceJpy = r.PriceJpy;
        v.FuelType = r.FuelType;
        v.Transmission = r.Transmission;
        v.BodyType = r.BodyType;
        v.Color = r.Color;
        v.EngineCc = r.EngineCc;
        v.Location = r.Location;
        v.Status = r.Status;
        v.Description = r.Description;
        v.ImageUrl = r.ImageUrl;
        v.AuctionHouse = r.AuctionHouse;
        v.OverallGrade = r.OverallGrade;
        v.ExteriorGrade = r.ExteriorGrade;
        v.InteriorGrade = r.InteriorGrade;
        v.Notes = r.Notes
            .Where(n => !string.IsNullOrWhiteSpace(n.Japanese) || !string.IsNullOrWhiteSpace(n.English))
            .Select(n => new SheetNote { Japanese = n.Japanese, English = n.English })
            .ToList();
    }

    private static VehicleDto ToDto(Vehicle v, bool withNotes) => new()
    {
        Id = v.Id,
        Make = v.Make,
        Model = v.Model,
        Year = v.Year,
        Mileage = v.Mileage,
        PriceJpy = v.PriceJpy,
        FuelType = v.FuelType,
        Transmission = v.Transmission,
        BodyType = v.BodyType,
        Color = v.Color,
        EngineCc = v.EngineCc,
        Location = v.Location,
        Status = v.Status,
        Description = v.Description,
        ImageUrl = v.ImageUrl,
        AuctionHouse = v.AuctionHouse,
        OverallGrade = v.OverallGrade,
        ExteriorGrade = v.ExteriorGrade,
        InteriorGrade = v.InteriorGrade,
        Notes = withNotes
            ? v.Notes.Select(n => new SheetNoteDto { Japanese = n.Japanese, English = n.English }).ToList()
            : new List<SheetNoteDto>()
    };
}