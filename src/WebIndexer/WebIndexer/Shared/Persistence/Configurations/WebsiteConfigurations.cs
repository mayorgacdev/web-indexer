using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebIndexer.Shared.Domain;
using WebIndexer.Shared.Persistence.DataSeed;

namespace WebIndexer.Shared.Persistence.Configurations;

public class WebsiteConfigurations : BaseConfigurations<Website>
{
    public override void Configure(EntityTypeBuilder<Website> builder)
    {
        base.Configure(builder);

        builder.Property(w => w.Url)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(w => w.Title)
            .HasMaxLength(500);

        builder.Property(w => w.Description)
            .HasMaxLength(2000);

        builder.HasIndex(w => w.Url)
            .IsUnique();

        builder.SeedWebsites();
    }
}
