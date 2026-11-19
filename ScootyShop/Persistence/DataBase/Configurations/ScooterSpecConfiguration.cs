using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ScootyShop.Domain.Entities;

namespace ScootyShop.Persistence.DataBase.Configurations;

public class ScooterSpecConfiguration : IEntityTypeConfiguration<ScooterSpec>
{
    public void Configure(EntityTypeBuilder<ScooterSpec> builder)
    {
        builder.ToTable("ScooterSpecs");

        builder.HasKey(x => x.Id);

   
        builder.HasOne(x => x.Scooter)
               .WithMany(s => s.Specs)
               .HasForeignKey(x => x.ScooterId)
               .OnDelete(DeleteBehavior.Cascade);   


        builder.Property(x => x.BatteryType)
               .IsRequired();


        builder.Property(x => x.Price)
               .HasPrecision(18, 2);

        builder.Property(x => x.Modes)
               .HasMaxLength(200);

     
        builder.HasIndex(x => new { x.ScooterId, x.BatteryType })
               .IsUnique();
    }
}