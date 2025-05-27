using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Condition
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<CarListing> CarListings { get; set; } = new List<CarListing>();
}
