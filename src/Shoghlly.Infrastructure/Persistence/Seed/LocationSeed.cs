using Microsoft.EntityFrameworkCore;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Seed;

public class LocationSeed : ISeeder
{
    public int Order => 2;

    public async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.Set<Governorate>().AnyAsync(ct))
            return;

        db.Set<Governorate>().AddRange(
            new Governorate
            {
                NameAr = "القاهرة",
                NameEn = "Cairo",
                Cities =
                {
                    new City { NameAr = "مدينة نصر", NameEn = "Nasr City" },
                    new City { NameAr = "المعادي", NameEn = "Maadi" },
                    new City { NameAr = "التجمع الخامس", NameEn = "New Cairo" }
                }
            },
            new Governorate
            {
                NameAr = "الجيزة",
                NameEn = "Giza",
                Cities =
                {
                    new City { NameAr = "الدقي", NameEn = "Dokki" },
                    new City { NameAr = "6 أكتوبر", NameEn = "6th of October" }
                }
            },
            new Governorate
            {
                NameAr = "الإسكندرية",
                NameEn = "Alexandria",
                Cities =
                {
                    new City { NameAr = "سموحة", NameEn = "Smouha" },
                    new City { NameAr = "المنتزه", NameEn = "Montaza" }
                }
            });

        await db.SaveChangesAsync(ct);
    }
}