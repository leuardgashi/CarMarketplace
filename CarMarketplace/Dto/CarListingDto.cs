namespace CarMarketplace.Dto
{
    public class CarListingDto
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

        public string? PrimaryImageUrl { get; set; }
    }

    public class CarListingRequest
    {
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
    }
}
