using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class FuelType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CarListing> CarListings { get; set; } = new List<CarListing>();
}
