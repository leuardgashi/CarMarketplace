namespace CarMarketplace.Dto
{
    public class AddressDto
    {
        public int Id { get; set; }

        public string? StreetAddress { get; set; }

        public string? PostalCode { get; set; }

        public int CityId { get; set; }
    }

    public class AddressRequest
    {
        public string? StreetAddress { get; set; }

        public string? PostalCode { get; set; }

        public int CityId { get; set; }
    }
}
