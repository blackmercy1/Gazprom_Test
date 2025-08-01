using GazpromBackendTest.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GazpromBackendTest.Infrastructure.Persistence.Configuration;

public class SupplierConfiguration() : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");
        
        builder.HasKey(s => s.Id);
        builder
            .Property(s => s.Id)
            .ValueGeneratedOnAdd();

        builder
            .Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder
            .Property(s => s.CreatedDate)
            .IsRequired()
            .HasColumnType("datetime");

        builder
            .HasIndex(s => s.Name)
            .HasDatabaseName("IX_Suppliers_Name");
        
        builder
            .HasMany(s => s.Offers)
            .WithOne(o => o.Supplier)
            .HasForeignKey(o => o.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasData(
            new Supplier(1, "Global Logistics Inc.", new DateTime(2023, 1, 15)),
            new Supplier(2, "Tech Solutions Ltd.", new DateTime(2023, 2, 20)),
            new Supplier(3, "Eco Products Co.", new DateTime(2023, 3, 10)),
            new Supplier(4, "Innovate Supply Chain", new DateTime(2023, 4, 5)),
            new Supplier(5, "Prime Manufacturers", new DateTime(2023, 5, 1)),
            new Supplier(6, "Future Ventures Group", new DateTime(2023, 6, 18)),
            new Supplier(7, "Alpha Distributors", new DateTime(2023, 7, 22)),
            new Supplier(8, "Beta Components", new DateTime(2023, 8, 30)),
            new Supplier(9, "Sigma Services LLC", new DateTime(2023, 9, 12)),
            new Supplier(10, "Delta Innovations", new DateTime(2023, 10, 25)),
            new Supplier(11, "Evergreen Supplies", new DateTime(2023, 11, 7)),
            new Supplier(12, "Peak Performance Parts", new DateTime(2023, 12, 14)),
            new Supplier(13, "United Industrial", new DateTime(2024, 1, 3)),
            new Supplier(14, "Dynamic Solutions AG", new DateTime(2024, 2, 9)),
            new Supplier(15, "Nexus Global Corp.", new DateTime(2024, 3, 21))
        );
    }
}
