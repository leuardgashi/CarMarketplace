namespace CarMarketplace.Dto
{
    public class FavoriteDto
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int? CarId { get; set; }
    }

    public class FavoriteRequest
    {
        public int? UserId { get; set; }

        public int? CarId { get; set; }
    }
}
