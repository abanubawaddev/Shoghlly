using Microsoft.EntityFrameworkCore;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Infrastructure.Persistence;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Infrastructure.Persistence.Seed;

public class CategorySeed : ISeeder
{
    public int Order => 3;

    public async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.Set<Category>().AnyAsync(ct))
            return;

        db.Set<Category>().AddRange(
            new Category
            {
                NameAr = "نجارة",
                NameEn = "Carpentry",
                Children =
                {
                    new Category { NameAr = "أبواب وشبابيك", NameEn = "Doors & Windows" },
                    new Category { NameAr = "أثاث", NameEn = "Furniture" }
                }
            },
            new Category
            {
                NameAr = "سباكة",
                NameEn = "Plumbing",
                Children =
                {
                    new Category { NameAr = "إصلاح تسريب", NameEn = "Leak Repair" },
                    new Category { NameAr = "تركيب", NameEn = "Installation" }
                }
            },
            new Category
            {
                NameAr = "نقاشة",
                NameEn = "Painting",
                Children =
                {
                    new Category { NameAr = "دهانات داخلية", NameEn = "Interior Painting" },
                    new Category { NameAr = "دهانات خارجية", NameEn = "Exterior Painting" }
                }
            });

        await db.SaveChangesAsync(ct);
    }
}