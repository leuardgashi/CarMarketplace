namespace CarMarketplace.Dto
{
    public class CarFilterDto
    {
        public int? BrandId { get; set; }

        public int? ModelId { get; set; }

        public int? FuelTypeId { get; set; }

        public int? TransmissionTypeId { get; set; }

        public int? BodyTypeId { get; set; }

        public int? ConditionId { get; set; }

        public int? ManufactureYearFrom { get; set; }

        public int? ManufactureYearTo { get; set; }

        public decimal? PriceFrom { get; set; }

        public decimal? PriceTo { get; set; }

        public int? MileageFrom { get; set; }

        public int? MileageTo { get; set; }

        public List<int>? FeatureIds { get; set; }

        public string? SearchKeyword { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 12;
    }
}
