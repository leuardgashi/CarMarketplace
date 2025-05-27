using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class Address
{
    public int Id { get; set; }

    public string? StreetAddress { get; set; }

    public string? PostalCode { get; set; }

    public int CityId { get; set; }

    public virtual ICollection<CarListing> CarListings { get; set; } = new List<CarListing>();

    public virtual City City { get; set; } = null!;

    public virtual ICollection<Dealer> Dealers { get; set; } = new List<Dealer>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
