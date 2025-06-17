namespace CarMarketplace.Dto
{
    public class ReviewDto
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int? DealerId { get; set; }

        public int? Rating { get; set; }

        public string? Comment { get; set; }
    }

    public class ReviewRequest
    {
        public int? UserId { get; set; }

        public int? DealerId { get; set; }

        public int? Rating { get; set; }

        public string? Comment { get; set; }
    }
}
