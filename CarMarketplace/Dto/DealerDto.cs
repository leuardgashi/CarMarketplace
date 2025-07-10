namespace CarMarketplace.Dto
{
    public class DealerDto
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
    }

    public class DealerResponse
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
    }

    public class DealerRequest
    {
        public string CompanyName { get; set; } = null!;

        public string? Description { get; set; }

        public string? Website { get; set; }

        public string? PhoneNumber { get; set; }

        public int? AddressId { get; set; }

        public string? TaxId { get; set; }

        public int? UserId { get; set; }
    }
}
