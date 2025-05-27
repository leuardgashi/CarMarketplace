using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class CarFeature
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<CarFeatureValue> CarFeatureValues { get; set; } = new List<CarFeatureValue>();
}
