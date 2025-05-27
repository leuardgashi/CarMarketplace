using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Brand
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? BrandImage { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<CarListing> CarListings { get; set; } = new List<CarListing>();

    public virtual ICollection<Model> Models { get; set; } = new List<Model>();
}
