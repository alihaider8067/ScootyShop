using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScootyShop.Domain.Entities;

namespace ScootyShop.Persistence.DataBase.Configurations;

public class ScooterConfiguration : IEntityTypeConfiguration<ScooterTable>
{
    public void Configure(EntityTypeBuilder<ScooterTable> builder)
    {
        builder.ToTable("ScooterTables");   

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(x => x.Slug)
               .HasMaxLength(200);

        builder.Property(x => x.ImageUrl)
               .HasMaxLength(500);


        builder.HasIndex(x => x.Slug)
               .IsUnique()
               .HasFilter("[Slug] IS NOT NULL");
    }
}