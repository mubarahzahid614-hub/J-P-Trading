using JPTrading.Api.Data;
using JPTrading.Api.Dtos;
using JPTrading.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CountriesController(AppDbContext db) => _db = db;

    // Public: vehicle pages need the rates without a login
    [HttpGet]
    public async Task<ActionResult<List<CountryDto>>> GetAll()
    {
        var items = await _db.Countries.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        return Ok(items.Select(ToDto).ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CountryDto>> Create(CountryRequest req)
    {
        var name = req.Name.Trim();
        if (await _db.Countries.AnyAsync(c => c.Name == name))
            return Conflict(new { message = "This country already exists." });

        var c = new Country
        {
            Name = name,
            Currency = req.Currency.Trim().ToUpper(),
            RatePerJpy = req.RatePerJpy,
            DutyPercent = req.DutyPercent
        };

        _db.Countries.Add(c);
        await _db.SaveChangesAsync();
        return Ok(ToDto(c));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CountryDto>> Update(int id, CountryRequest req)
    {
        var c = await _db.Countries.FindAsync(id);
        if (c == null) return NotFound(new { message = "Country not found." });

        c.Name = req.Name.Trim();
        c.Currency = req.Currency.Trim().ToUpper();
        c.RatePerJpy = req.RatePerJpy;
        c.DutyPercent = req.DutyPercent;

        await _db.SaveChangesAsync();
        return Ok(ToDto(c));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _db.Countries.CountAsync() <= 1)
            return BadRequest(new { message = "At least one country must remain." });

        var c = await _db.Countries.FindAsync(id);
        if (c == null) return NotFound(new { message = "Country not found." });

        _db.Countries.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static CountryDto ToDto(Country c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Currency = c.Currency,
        RatePerJpy = c.RatePerJpy,
        DutyPercent = c.DutyPercent
    };
}