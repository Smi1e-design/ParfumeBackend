using Microsoft.EntityFrameworkCore;
using PerfumeShop.Application.Common.Interfaces;
using PerfumeShop.Domain.Entities;
using PerfumeShop.Domain.Enums;
using PerfumeShop.Infrastructure.Services;

namespace PerfumeShop.Infrastructure.Persistence;

public sealed class DbSeeder(PerfumeShopDbContext dbContext, IPasswordHasher passwordHasher)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        await EnsurePerfumeImageColumnsAsync(cancellationToken);
        await EnsurePerfumeImageCacheTableAsync(cancellationToken);
        await EnsureOrderCheckoutColumnsAsync(cancellationToken);

        if (!await dbContext.Roles.AnyAsync(cancellationToken))
        {
            await dbContext.Roles.AddRangeAsync(
                new[]
                {
                    new Role { Name = "Admin" },
                    new Role { Name = "Client" }
                },
                cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Brands.AnyAsync(cancellationToken))
        {
            await dbContext.Brands.AddRangeAsync(GetBrands(), cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Categories.AnyAsync(cancellationToken))
        {
            await dbContext.Categories.AddRangeAsync(GetCategories(), cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await NormalizeBrandLogoUrlsAsync(cancellationToken);

        if (!await dbContext.Users.AnyAsync(cancellationToken))
        {
            var adminRole = await dbContext.Roles.FirstAsync(x => x.Name == "Admin", cancellationToken);
            var clientRole = await dbContext.Roles.FirstAsync(x => x.Name == "Client", cancellationToken);

            var admin = new User
            {
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@perfumeshop.com",
                PasswordHash = passwordHasher.Hash("Admin123!"),
                PhoneNumber = "+1000000001",
                Address = "Luxury HQ",
                RoleId = adminRole.Id,
                Cart = new Cart()
            };

            var client = new User
            {
                FirstName = "Client",
                LastName = "Demo",
                Email = "client@perfumeshop.com",
                PasswordHash = passwordHasher.Hash("Client123!"),
                PhoneNumber = "+1000000002",
                Address = "Demo Street 42",
                RoleId = clientRole.Id,
                Cart = new Cart()
            };

            await dbContext.Users.AddRangeAsync(new[] { admin, client }, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Perfumes.AnyAsync(cancellationToken))
        {
            var brands = await dbContext.Brands.OrderBy(x => x.Name).ToListAsync(cancellationToken);
            var categories = await dbContext.Categories.OrderBy(x => x.Name).ToListAsync(cancellationToken);
            var perfumes = GeneratePerfumes(brands, categories);
            await dbContext.Perfumes.AddRangeAsync(perfumes, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await NormalizePerfumeImageUrlsAsync(cancellationToken);

        if (!await dbContext.Ratings.AnyAsync(cancellationToken))
        {
            var user = await dbContext.Users.FirstAsync(x => x.Email == "client@perfumeshop.com", cancellationToken);
            var perfumes = await dbContext.Perfumes.Take(12).ToListAsync(cancellationToken);

            foreach (var perfume in perfumes)
            {
                await dbContext.Ratings.AddAsync(new Rating
                {
                    UserId = user.Id,
                    PerfumeId = perfume.Id,
                    Value = Random.Shared.Next(4, 6)
                }, cancellationToken);

                await dbContext.Comments.AddAsync(new Comment
                {
                    UserId = user.Id,
                    PerfumeId = perfume.Id,
                    Text = $"Elegant composition with a memorable trail. {perfume.Name} feels polished and wearable.",
                    IsApproved = true
                }, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static List<Brand> GetBrands() =>
    [
        new() { Name = "Dior", Description = "French couture fragrances with polished elegance.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Dior") },
        new() { Name = "Chanel", Description = "Timeless signature perfumes with haute style.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Chanel") },
        new() { Name = "Armani", Description = "Italian refinement with sleek modern sensuality.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Armani") },
        new() { Name = "Hugo Boss", Description = "Clean energetic scents for confident everyday wear.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Hugo Boss") },
        new() { Name = "Jean Paul Gaultier", Description = "Bold statement perfumes with unforgettable character.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Jean Paul Gaultier") },
        new() { Name = "Lacoste", Description = "Sport-luxe fragrances with easy elegance.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Lacoste") },
        new() { Name = "Tom Ford", Description = "Opulent contemporary luxury with rich textures.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Tom Ford") },
        new() { Name = "Gucci", Description = "Fashion-forward perfumes blending glamour and edge.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Gucci") },
        new() { Name = "Versace", Description = "Radiant Mediterranean energy and bold identity.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Versace") },
        new() { Name = "Yves Saint Laurent", Description = "Iconic Parisian style with magnetic depth.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Yves Saint Laurent") },
        new() { Name = "Prada", Description = "Sophisticated minimalism with unusual refinement.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Prada") },
        new() { Name = "Paco Rabanne", Description = "Powerful crowd-pleasers with metallic charisma.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Paco Rabanne") },
        new() { Name = "Dolce & Gabbana", Description = "Warm sunlit sensuality with Italian attitude.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Dolce & Gabbana") },
        new() { Name = "Givenchy", Description = "Refined French elegance with modern poise.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Givenchy") },
        new() { Name = "Burberry", Description = "British sophistication with effortless style.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Burberry") },
        new() { Name = "Creed", Description = "Heritage perfumery with niche prestige appeal.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Creed") },
        new() { Name = "Valentino", Description = "Roman glamour with plush couture accents.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Valentino") },
        new() { Name = "Carolina Herrera", Description = "Modern chic with polished seductive energy.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Carolina Herrera") },
        new() { Name = "Montblanc", Description = "Elegant versatile scents with understated luxury.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Montblanc") },
        new() { Name = "Calvin Klein", Description = "Clean contemporary icons with wide appeal.", LogoUrl = ProductImageCatalog.GetBrandLogoUrl("Calvin Klein") }
    ];

    private static List<Category> GetCategories() =>
    [
        new() { Name = "Eau de Parfum", Description = "Rich long-lasting daily luxury." },
        new() { Name = "Eau de Toilette", Description = "Fresh versatile compositions." },
        new() { Name = "Niche Exclusive", Description = "Statement scents with artisanal depth." },
        new() { Name = "Gift Set", Description = "Curated premium gifting options." },
        new() { Name = "Travel Spray", Description = "Portable fragrance companions." },
        new() { Name = "Limited Edition", Description = "Seasonal and collectible launches." }
    ];

    private static List<Perfume> GeneratePerfumes(List<Brand> brands, List<Category> categories)
    {
        var prefixes = new[] { "Velvet", "Noir", "Lumiere", "Aurum", "Silk", "Midnight" };
        var suffixes = new[] { "Essence", "Elixir", "Reserve", "Absolu", "Veil", "Signature" };
        var topNotes = new[]
        {
            "Bergamot, Pink Pepper, Mandarin",
            "Grapefruit, Cardamom, Neroli",
            "Pear, Saffron, Blackcurrant",
            "Lemon, Ginger, Mint",
            "Orange Blossom, Raspberry, Mandarin"
        };
        var heartNotes = new[]
        {
            "Rose, Jasmine, Iris",
            "Lavender, Geranium, Violet",
            "Tuberose, Orange Blossom, Ylang-Ylang",
            "Cinnamon, Nutmeg, Clary Sage",
            "Fig Leaf, Sea Salt, Magnolia"
        };
        var baseNotes = new[]
        {
            "Amber, Vanilla, Sandalwood",
            "Patchouli, Vetiver, Cedarwood",
            "Tonka Bean, Musk, Benzoin",
            "Leather, Labdanum, Oakmoss",
            "Praline, Cashmeran, Incense"
        };
        var seasons = new[] { "Spring, Summer", "Autumn, Winter", "Spring, Autumn", "Summer, Winter", "All Season" };
        var longevities = new[] { "6-8 hours", "8-10 hours", "10-12 hours", "12+ hours" };
        var sillages = new[] { "Moderate", "Strong", "Soft to moderate", "Powerful" };
        var occasions = new[] { "Office", "Date Night", "Evening", "Formal", "Daily Luxury", "Special Occasion" };
        var descriptions = new[]
        {
            "A luminous blend that opens crisp and sparkling before settling into a creamy, elegant trail.",
            "Crafted to feel magnetic yet polished, this fragrance balances sensual depth with smooth modern freshness.",
            "An indulgent composition that wraps woods, florals, and amber into a quietly luxurious signature.",
            "Confident and refined, it evolves from bright citrus facets into a plush heart and addictive base."
        };

        var perfumes = new List<Perfume>();
        var counter = 0;

        foreach (var brand in brands)
        {
            for (var i = 0; i < 6; i++)
            {
                counter++;
                var perfumeName = $"{brand.Name} {prefixes[i % prefixes.Length]} {suffixes[(i + counter) % suffixes.Length]}";
                perfumes.Add(new Perfume
                {
                    Name = perfumeName,
                    BrandId = brand.Id,
                    CategoryId = categories[counter % categories.Count].Id,
                    Description = descriptions[counter % descriptions.Length],
                    Price = 79 + (counter % 8) * 18 + (brand.Name.Length % 7),
                    VolumeMl = counter % 3 == 0 ? 50 : counter % 3 == 1 ? 75 : 100,
                    Gender = (GenderType)(counter % 3),
                    ImageUrl = string.Empty,
                    ThumbnailUrl = string.Empty,
                    VerifiedImageUrl = string.Empty,
                    TopNotes = topNotes[counter % topNotes.Length],
                    MiddleNotes = heartNotes[counter % heartNotes.Length],
                    BaseNotes = baseNotes[counter % baseNotes.Length],
                    Seasons = seasons[counter % seasons.Length],
                    Longevity = longevities[counter % longevities.Length],
                    Sillage = sillages[counter % sillages.Length],
                    Occasion = occasions[counter % occasions.Length],
                    StockQuantity = 12 + (counter % 40),
                    CreatedAt = DateTime.UtcNow.AddDays(-counter)
                });
            }
        }

        return perfumes;
    }

    private async Task NormalizeBrandLogoUrlsAsync(CancellationToken cancellationToken)
    {
        var brands = await dbContext.Brands.ToListAsync(cancellationToken);
        var updated = false;

        foreach (var brand in brands)
        {
            var expectedLogoUrl = ProductImageCatalog.GetBrandLogoUrl(brand.Name);
            if (string.Equals(brand.LogoUrl, expectedLogoUrl, StringComparison.Ordinal))
            {
                continue;
            }

            brand.LogoUrl = expectedLogoUrl;
            updated = true;
        }

        if (updated)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task NormalizePerfumeImageUrlsAsync(CancellationToken cancellationToken)
    {
        var perfumes = await dbContext.Perfumes
            .Include(x => x.Brand)
            .ToListAsync(cancellationToken);
        var updated = false;

        foreach (var perfume in perfumes)
        {
            var brandName = perfume.Brand?.Name ?? string.Empty;
            var expectedImageUrl = ProductImageCatalog.GetPreferredCatalogImageUrl(brandName, perfume.Name, perfume.ImageUrl);
            var expectedThumbnailUrl = ProductImageCatalog.GetPreferredCatalogImageUrl(brandName, perfume.Name, perfume.ThumbnailUrl);
            var expectedVerifiedImageUrl = ProductImageCatalog.GetPreferredCatalogImageUrl(brandName, perfume.Name, perfume.VerifiedImageUrl);

            if (string.Equals(perfume.ImageUrl, expectedImageUrl, StringComparison.Ordinal)
                && string.Equals(perfume.ThumbnailUrl, expectedThumbnailUrl, StringComparison.Ordinal)
                && string.Equals(perfume.VerifiedImageUrl, expectedVerifiedImageUrl, StringComparison.Ordinal))
            {
                continue;
            }

            perfume.ImageUrl = expectedImageUrl;
            perfume.ThumbnailUrl = expectedThumbnailUrl;
            perfume.VerifiedImageUrl = expectedVerifiedImageUrl;
            updated = true;
        }

        if (updated)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task EnsurePerfumeImageColumnsAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            ALTER TABLE "Perfumes" ADD COLUMN IF NOT EXISTS "ThumbnailUrl" character varying(500) NOT NULL DEFAULT '';
            ALTER TABLE "Perfumes" ADD COLUMN IF NOT EXISTS "VerifiedImageUrl" character varying(500) NOT NULL DEFAULT '';
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }

    private async Task EnsurePerfumeImageCacheTableAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS "PerfumeImageCaches" (
                "Id" uuid NOT NULL,
                "Brand" character varying(120) NOT NULL,
                "PerfumeName" character varying(160) NOT NULL,
                "ImageUrl" character varying(500) NOT NULL,
                "ThumbnailUrl" character varying(500) NOT NULL DEFAULT '',
                "VerifiedImageUrl" character varying(500) NOT NULL DEFAULT '',
                "Source" character varying(250) NOT NULL,
                "Verified" boolean NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL,
                CONSTRAINT "PK_PerfumeImageCaches" PRIMARY KEY ("Id")
            );

            ALTER TABLE "PerfumeImageCaches" ADD COLUMN IF NOT EXISTS "ThumbnailUrl" character varying(500) NOT NULL DEFAULT '';
            ALTER TABLE "PerfumeImageCaches" ADD COLUMN IF NOT EXISTS "VerifiedImageUrl" character varying(500) NOT NULL DEFAULT '';

            CREATE UNIQUE INDEX IF NOT EXISTS "IX_PerfumeImageCaches_Brand_PerfumeName"
            ON "PerfumeImageCaches" ("Brand", "PerfumeName");
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }

    private async Task EnsureOrderCheckoutColumnsAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "RecipientName" character varying(120) NOT NULL DEFAULT '';
            ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "RecipientPhone" character varying(30) NOT NULL DEFAULT '';
            ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "DeliveryAddress" character varying(250) NOT NULL DEFAULT '';
            ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "PaymentMethod" character varying(40) NOT NULL DEFAULT '';
            ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "PaymentCardLabel" character varying(80) NOT NULL DEFAULT '';
            ALTER TABLE "Orders" ADD COLUMN IF NOT EXISTS "Notes" character varying(500) NOT NULL DEFAULT '';
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }
}
