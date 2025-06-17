namespace CarMarketplace.Dto
{
    public class CarImageDto
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        public string? ImageUrl { get; set; }

        public bool? IsPrimary { get; set; }
    }

    public class CarImageRequest
    {
        public int CarId { get; set; }

        public string? ImageUrl { get; set; }

        public bool? IsPrimary { get; set; }
    }
}
