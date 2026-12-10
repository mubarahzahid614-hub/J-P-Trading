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

        if (string.Equals(config["Seed:SampleVehicles"], "true", StringComparison.OrdinalIgnoreCase)
            && !db.Vehicles.Any())
        {
            db.Vehicles.AddRange(SampleVehicles());
        }

        db.SaveChanges();
    }

    private static readonly (string, string) NoRepair = ("修復歴なし", "No accident repair history");
    private static readonly (string, string) InteriorClean = ("内装きれい", "Interior clean");
    private static readonly (string, string) MileageOk = ("走行距離確認済み", "Mileage verified");
    private static readonly (string, string) Scratches = ("小キズあり", "Small scratches");
    private static readonly (string, string) DoorDent = ("ドアに小さなへこみ", "Small dent on door");
    private static readonly (string, string) BumperScrape = ("フロントバンパー擦り傷", "Scrape on front bumper");
    private static readonly (string, string) NoSmoke = ("タバコ臭なし", "No cigarette smell");
    private static readonly (string, string) EngineGood = ("エンジン良好", "Engine in good condition");

    private static Vehicle V(string make, string model, int year, int km, long price,
        string fuel, string trans, string body, string color, int cc, string loc, string desc,
        string house, string overall, string ext, string inter,
        params (string jp, string en)[] notes) => new()
        {
            Make = make,
            Model = model,
            Year = year,
            Mileage = km,
            PriceJpy = price,
            FuelType = fuel,
            Transmission = trans,
            BodyType = body,
            Color = color,
            EngineCc = cc,
            Location = loc,
            Description = desc,
            Status = "Available",
            AuctionHouse = house,
            OverallGrade = overall,
            ExteriorGrade = ext,
            InteriorGrade = inter,
            Notes = notes.Select(n => new SheetNote { Japanese = n.jp, English = n.en }).ToList()
        };

    private static List<Vehicle> SampleVehicles() => new()
    {
        V("Toyota", "Prius", 2018, 52000, 1450000, "Hybrid", "Automatic", "Hatchback", "White", 1800, "Yokohama",
          "Fuel efficient hybrid with clean interior.", "USS Tokyo", "4.5", "B", "B", NoRepair, BumperScrape, InteriorClean),
        V("Honda", "Fit", 2017, 61000, 950000, "Petrol", "Automatic", "Hatchback", "Silver", 1300, "Osaka",
          "Compact and easy to drive in the city.", "HAA Kobe", "4", "B", "C", NoRepair, DoorDent, NoSmoke),
        V("Toyota", "Corolla Axio", 2019, 38000, 1300000, "Petrol", "Automatic", "Sedan", "Pearl White", 1500, "Nagoya",
          "Low mileage sedan in very good condition.", "TAA Chubu", "4.5", "A", "B", NoRepair, MileageOk, InteriorClean),
        V("Suzuki", "Alto", 2020, 24000, 780000, "Petrol", "Automatic", "Kei Car", "Red", 660, "Tokyo",
          "Light kei car, very low running cost.", "USS Tokyo", "4", "B", "B", NoRepair, Scratches),
        V("Nissan", "Note e-Power", 2018, 47000, 1100000, "Hybrid", "Automatic", "Hatchback", "Blue", 1200, "Yokohama",
          "e-Power hybrid with smooth drive.", "USS Yokohama", "4", "B", "B", NoRepair, EngineGood),
        V("Toyota", "Land Cruiser Prado", 2016, 78000, 3900000, "Diesel", "Automatic", "SUV", "Black", 2800, "Osaka",
          "Strong 4WD SUV for rough roads.", "HAA Kobe", "4", "B", "B", NoRepair, BumperScrape, MileageOk),
        V("Honda", "Vezel", 2018, 43000, 1600000, "Hybrid", "Automatic", "SUV", "Grey", 1500, "Tokyo",
          "Stylish compact SUV hybrid.", "USS Tokyo", "4.5", "B", "A", NoRepair, InteriorClean, NoSmoke),
        V("Mazda", "CX-5", 2017, 66000, 1700000, "Diesel", "Automatic", "SUV", "Red", 2200, "Nagoya",
          "Diesel SUV with good power and comfort.", "TAA Chubu", "4", "B", "B", NoRepair, DoorDent),
        V("Toyota", "Hiace", 2017, 90000, 2400000, "Diesel", "Automatic", "Van", "White", 2800, "Yokohama",
          "Spacious van for passengers or cargo.", "USS Yokohama", "3.5", "C", "C", Scratches, MileageOk),
        V("Daihatsu", "Tanto", 2019, 30000, 850000, "Petrol", "Automatic", "Kei Car", "Pink", 660, "Osaka",
          "Roomy kei car with sliding door.", "HAA Kobe", "4", "B", "B", NoRepair, InteriorClean)
    };
}