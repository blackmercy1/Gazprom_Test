using GazpromBackendTest.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GazpromBackendTest.Infrastructure.Persistence.Configuration;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("offers");

        builder.HasKey(o => o.Id);
        builder
            .Property(o => o.Id)
            .ValueGeneratedOnAdd();

        builder
            .Property(o => o.Brand)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(o => o.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(o => o.RegistrationDate)
            .IsRequired()
            .HasColumnType("datetime");

        builder
            .Property(o => o.SupplierId)
            .IsRequired();

        builder
            .HasIndex(o => o.Brand)
            .HasDatabaseName("IX_Offers_Brand");

        builder
            .HasIndex(o => o.Model)
            .HasDatabaseName("IX_Offers_Model");

        builder
            .HasOne(o => o.Supplier)
            .WithMany(s => s.Offers)
            .HasForeignKey(o => o.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasData(
                new Offer(1,"Apple", "Macbook m3 pro", 2, new DateTime(2023, 1, 15)),
                new Offer(2,"Apple", "Macbook m4 pro", 1, new DateTime(2023, 1, 15)),
                new Offer(3,"Apple", "Macbook m1 pro", 3, new DateTime(2023, 1, 15)),
                new Offer(4,"Apple", "Macbook m3 pro", 4, new DateTime(2023, 1, 15)),
                new Offer(5,"Apple", "Macbook m2 pro", 5, new DateTime(2023, 1, 15))
            );
    }
}