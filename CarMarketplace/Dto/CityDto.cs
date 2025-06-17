namespace CarMarketplace.Dto
{
    public class CityDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int CountryId { get; set; }

        public string? PostalCode { get; set; }
    }

    public class CityRequest
    {
        public string Name { get; set; } = null!;

        public int CountryId { get; set; }

        public string? PostalCode { get; set; }
    }
}
