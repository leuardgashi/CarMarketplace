namespace CarMarketplace.Dto
{
    public class ModelDto
    {
        public int Id { get; set; }

        public int BrandId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }

    public class ModelRequest
    {
        public int BrandId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
