using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Favorite
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? CarId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual CarListing? Car { get; set; }

    public virtual User? User { get; set; }
}
