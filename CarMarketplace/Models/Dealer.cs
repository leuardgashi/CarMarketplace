using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Dealer
{
    public int Id { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Description { get; set; }

    public string? DealerImage { get; set; }

    public string? Website { get; set; }

    public string? PhoneNumber { get; set; }

    public int? AddressId { get; set; }

    public string? TaxId { get; set; }

    public int? UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Address? Address { get; set; }

    public virtual ICollection<CarListing> CarListings { get; set; } = new List<CarListing>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual User? User { get; set; }
}
