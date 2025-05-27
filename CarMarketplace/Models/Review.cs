using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Review
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? DealerId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Dealer? Dealer { get; set; }

    public virtual User? User { get; set; }
}
