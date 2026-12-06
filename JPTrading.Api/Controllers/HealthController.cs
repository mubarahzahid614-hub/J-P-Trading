using JPTrading.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _db;

    public HealthController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        status = "ok",
        users = _db.Users.Count(),
        vehicles = _db.Vehicles.Count(),
        countries = _db.Countries.Count()
    });
}