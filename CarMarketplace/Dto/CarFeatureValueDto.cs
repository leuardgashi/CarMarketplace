namespace CarMarketplace.Dto
{
    public class CarFeatureValueDto
    {
        public int Id { get; set; }

        public int? CarId { get; set; }

        public int? FeatureId { get; set; }
    }

    public class CarFeatureValueRequest
    {
        public int? CarId { get; set; }

        public int? FeatureId { get; set; }
    }
}
