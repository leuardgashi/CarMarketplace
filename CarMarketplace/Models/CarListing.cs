using System;
using System.Collections.Generic;

namespace CarMarketplace.Models;

public partial class CarListing
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public int UserId { get; set; }

    public decimal? Price { get; set; }

    public string? Currency { get; set; }

    public int? MileageKm { get; set; }

    public DateTime? FirstRegistrationDate { get; set; }

    public DateTime? RegistrationExpiryDate { get; set; }

    public int? FuelTypeId { get; set; }

    public int? TransmissionTypeId { get; set; }

    public int? BodyTypeId { get; set; }

    public int? PowerHp { get; set; }

    public decimal? EngineSize { get; set; }

    public string? Color { get; set; }

    public int? Doors { get; set; }

    public int? Seats { get; set; }

    public int? ConditionId { get; set; }

    public string Vin { get; set; } = null!;

    public int? ManufactureYear { get; set; }

    public int? BrandId { get; set; }

    public int? ModelId { get; set; }

    public int? AddressId { get; set; }

    public int? DealerId { get; set; }

    public int? CarStatusId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Address? Address { get; set; }

    public virtual BodyType? BodyType { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual ICollection<CarFeatureValue> CarFeatureValues { get; set; } = new List<CarFeatureValue>();

    public virtual ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();

    public virtual CarStatus? CarStatus { get; set; }

    public virtual Condition? Condition { get; set; }

    public virtual Dealer? Dealer { get; set; }

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual FuelType? FuelType { get; set; }

    public virtual Model? Model { get; set; }

    public virtual TransmissionType? TransmissionType { get; set; }

    public virtual User User { get; set; } = null!;
}
