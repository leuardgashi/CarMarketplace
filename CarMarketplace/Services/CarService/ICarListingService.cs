using CarMarketplace.Dto;

namespace CarMarketplace.Services.CarService
{
    public interface ICarListingService
    {
        Task<List<CarListingDto>> FilterCarListingsAsync(CarFilterDto filterDto);
    }
}
