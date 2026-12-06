using JPTrading.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace JPTrading.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, IConfiguration config)
    {
        if (!db.Users.Any(u => u.Role == "Admin"))
        {
            var admin = new User
            {
                FullName = "Administrator",
                Email = config["Seed:AdminEmail"] ?? "admin@jptrading.com",
                Country = "Japan",
                Role = "Admin"
            };
            admin.PasswordHash = new PasswordHasher<User>()
                .HashPassword(admin, config["Seed:AdminPassword"] ?? "Admin@12345");
            db.Users.Add(admin);
        }

        if (!db.Countries.Any())
        {
            db.Countries.AddRange(
                new Country { Name = "Pakistan", Currency = "PKR", RatePerJpy = 1.85m, DutyPercent = 50 },
                new Country { Name = "Kenya", Currency = "KES", RatePerJpy = 0.86m, DutyPercent = 35 },
                new Country { Name = "Tanzania", Currency = "TZS", RatePerJpy = 17m, DutyPercent = 30 },
                new Country { Name = "Uganda", Currency = "UGX", RatePerJpy = 24m, DutyPercent = 30 },
                new Country { Name = "Zambia", Currency = "ZMW", RatePerJpy = 0.18m, DutyPercent = 25 },
                new Country { Name = "Bangladesh", Currency = "BDT", RatePerJpy = 0.79m, DutyPercent = 60 },
                new Country { Name = "Sri Lanka", Currency = "LKR", RatePerJpy = 2.0m, DutyPercent = 70 },
                new Country { Name = "United Kingdom", Currency = "GBP", RatePerJpy = 0.0050m, DutyPercent = 10 },
                new Country { Name = "UAE", Currency = "AED", RatePerJpy = 0.024m, DutyPercent = 5 });
        }

        if (!db.BankInfos.Any())
        {
            db.BankInfos.Add(new BankInfo
            {
                BankName = "Mitsui Sumitomo Bank",
                AccountTitle = "J.P Trading Co. Ltd",
                AccountNumber = "1234567890",
                Iban = "JP00 0000 0000 0000 0000 00",
                SwiftCode = "SMBCJPJT",
                Branch = "Yokohama Branch"
            });
        }

        db.SaveChanges();
    }
}