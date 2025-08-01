using GazpromBackendTest.Domain.Common;

namespace GazpromBackendTest.Domain.Entities;

public sealed class Offer : Entity<int>
{
    public string Brand { get; init; } = null!;
    public string Model { get; init; } = null!;
    public DateTime RegistrationDate { get; init; }
    public int SupplierId { get; init; } 
    
    public Supplier Supplier { get; } = null!;

    public Offer(
        string brand,
        string model,
        int supplierId,
        DateTime registrationDate)
    {
        Brand = brand;
        Model = model;
        SupplierId = supplierId;
        RegistrationDate = registrationDate;
    }

    //Constructor for HasData method
    public Offer(
        int id,
        string brand,
        string model,
        int supplierId,
        DateTime registrationDate) : base(id)
    {
        Brand = brand;
        Model = model;
        SupplierId = supplierId;
        RegistrationDate = registrationDate;
    }
    
#pragma warning disable CS8618
    private Offer()  { }
#pragma warning restore CS8618
}