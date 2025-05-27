using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class CarFeatureValue
{
    public int Id { get; set; }

    public int? CarId { get; set; }

    public int? FeatureId { get; set; }

    public virtual CarListing? Car { get; set; }

    public virtual CarFeature? Feature { get; set; }
}
