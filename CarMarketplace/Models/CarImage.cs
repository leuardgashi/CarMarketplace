using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class CarImage
{
    public int Id { get; set; }

    public int CarId { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsPrimary { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CarListing Car { get; set; } = null!;
}
