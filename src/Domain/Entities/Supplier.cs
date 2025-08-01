using GazpromBackendTest.Domain.Common;

namespace GazpromBackendTest.Domain.Entities;

public sealed class Supplier : Entity<int>
{
    public string Name { get; init; } = null!;
    public DateTime CreatedDate { get; init; }
        
    public ICollection<Offer> Offers { get; } = new List<Offer>();
        
    public Supplier(
        string name,
        DateTime createdDate) : base(0)
    {
        Name = name;
        CreatedDate = createdDate;
    }
    
    // //Constructor for HasData method
    public Supplier(
        int id,
        string name,
        DateTime createdDate) : base(id)
    {
        Name = name;
        CreatedDate = createdDate;
    }
        
#pragma warning disable CS8618
    private Supplier()  { }
#pragma warning restore CS8618
}