using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Model
{
    public int Id { get; set; }

    public int BrandId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual ICollection<CarListing> CarListings { get; set; } = new List<CarListing>();
}
