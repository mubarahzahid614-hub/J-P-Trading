using JPTrading.Api.Data;
using JPTrading.Api.Dtos;
using JPTrading.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JPTrading.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BankController : ControllerBase
{
    private readonly AppDbContext _db;

    public BankController(AppDbContext db) => _db = db;

    // Any logged in user (buyers need it to pay)
    [HttpGet]
    public async Task<ActionResult<BankDto>> Get()
    {
        var b = await _db.BankInfos.AsNoTracking().FirstOrDefaultAsync() ?? new BankInfo();
        return Ok(ToDto(b));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<ActionResult<BankDto>> Update(BankDto req)
    {
        var b = await _db.BankInfos.FirstOrDefaultAsync();
        if (b == null)
        {
            b = new BankInfo();
            _db.BankInfos.Add(b);
        }

        b.BankName = req.BankName;
        b.AccountTitle = req.AccountTitle;
        b.AccountNumber = req.AccountNumber;
        b.Iban = req.Iban;
        b.SwiftCode = req.SwiftCode;
        b.Branch = req.Branch;

        await _db.SaveChangesAsync();
        return Ok(ToDto(b));
    }

    private static BankDto ToDto(BankInfo b) => new()
    {
        BankName = b.BankName,
        AccountTitle = b.AccountTitle,
        AccountNumber = b.AccountNumber,
        Iban = b.Iban,
        SwiftCode = b.SwiftCode,
        Branch = b.Branch
    };
}