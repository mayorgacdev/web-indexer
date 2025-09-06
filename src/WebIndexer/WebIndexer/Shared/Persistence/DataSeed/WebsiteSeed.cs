using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebIndexer.Shared.Domain;

namespace WebIndexer.Shared.Persistence.DataSeed;

public static class WebsiteSeed
{
    public static void SeedWebsites(this EntityTypeBuilder<Website> modelBuilder)
    {
        modelBuilder.HasData(
            new Website
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000005"),
                Url = "https://www.google.com",
                Title = "Google",
                Description = "Search the world's information, including webpages, images, videos and more.",
                FaviconUrl = "https://www.google.com/favicon.ico",
                PageCount = 1000000000,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Website
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000004"),
                Url = "https://www.github.com",
                Title = "GitHub",
                Description = "GitHub is where over 100 million developers shape the future of software, together.",
                FaviconUrl = "https://github.com/favicon.ico",
                PageCount = 50000000,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Website
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Url = "https://www.stackoverflow.com",
                Title = "Stack Overflow",
                Description = "Stack Overflow is the largest, most trusted online community for developers to learn, share their programming knowledge, and build their careers.",
                FaviconUrl = "https://stackoverflow.com/favicon.ico",
                PageCount = 25000000,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Website
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Url = "https://www.microsoft.com",
                Title = "Microsoft",
                Description = "At Microsoft, our mission is to empower every person and every organization on the planet to achieve more.",
                FaviconUrl = "https://www.microsoft.com/favicon.ico",
                PageCount = 75000000,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Website
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Url = "https://www.apple.com",
                Title = "Apple",
                Description = "Apple Inc. is an American multinational technology company that specializes in consumer electronics, computer software, and online services.",
                FaviconUrl = "https://www.apple.com/favicon.ico",
                PageCount = 60000000,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
