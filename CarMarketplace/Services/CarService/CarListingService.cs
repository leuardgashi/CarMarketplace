using CarMarketplace.Data;
using CarMarketplace.Dto;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Services.CarService
{
    public class CarListingService : ICarListingService
    {
        private readonly CarDbContext _context;

        public CarListingService(CarDbContext context)
        {
            _context = context;
        }

        public async Task<List<CarListingDto>> FilterCarListingsAsync(CarFilterDto filter)
        {
            var query = _context.CarListings
                .Include(c => c.Brand)
                .Include(c => c.Model)
                .Include(c => c.FuelType)
                .Include(c => c.TransmissionType)
                .Include(c => c.BodyType)
                .Include(c => c.Condition)
                .Include(c => c.CarImages)
                .Include(c => c.CarFeatureValues)
                    .ThenInclude(fv => fv.Feature)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SearchKeyword))
            {
                string keyword = filter.SearchKeyword.Trim().ToLower();
                query = query.Where(c =>
                    (!string.IsNullOrEmpty(c.Title) && c.Title.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(c.Description) && c.Description.ToLower().Contains(keyword)));
            }

            if (filter.BrandId.HasValue)
                query = query.Where(c => c.BrandId == filter.BrandId);

            if (filter.ModelId.HasValue)
                query = query.Where(c => c.ModelId == filter.ModelId);

            if (filter.FuelTypeId.HasValue)
                query = query.Where(c => c.FuelTypeId == filter.FuelTypeId);

            if (filter.TransmissionTypeId.HasValue)
                query = query.Where(c => c.TransmissionTypeId == filter.TransmissionTypeId);

            if (filter.BodyTypeId.HasValue)
                query = query.Where(c => c.BodyTypeId == filter.BodyTypeId);

            if (filter.ConditionId.HasValue)
                query = query.Where(c => c.ConditionId == filter.ConditionId);

            if (filter.ManufactureYearFrom.HasValue)
                query = query.Where(c => c.ManufactureYear >= filter.ManufactureYearFrom.Value);

            if (filter.ManufactureYearTo.HasValue)
                query = query.Where(c => c.ManufactureYear <= filter.ManufactureYearTo.Value);

            if (filter.PriceFrom.HasValue)
                query = query.Where(c => c.Price >= filter.PriceFrom.Value);

            if (filter.PriceTo.HasValue)
                query = query.Where(c => c.Price <= filter.PriceTo.Value);

            if (filter.MileageFrom.HasValue)
                query = query.Where(c => c.MileageKm >= filter.MileageFrom.Value);

            if (filter.MileageTo.HasValue)
                query = query.Where(c => c.MileageKm <= filter.MileageTo.Value);

            if (filter.FeatureIds != null && filter.FeatureIds.Any())
            {
                query = query.Where(c =>
                    c.CarFeatureValues.Any(fv =>
                        fv.FeatureId.HasValue && filter.FeatureIds.Contains(fv.FeatureId.Value)));
            }

            query = query
                .Where(c => c.IsActive == true)
                .OrderByDescending(c => c.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize);

            var results = await query.ToListAsync();

            var carDtos = results.Select(c => new CarListingDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                UserId = c.UserId,
                Price = c.Price,
                Currency = c.Currency,
                MileageKm = c.MileageKm,
                FirstRegistrationDate = c.FirstRegistrationDate,
                RegistrationExpiryDate = c.RegistrationExpiryDate,
                FuelTypeId = c.FuelTypeId,
                TransmissionTypeId = c.TransmissionTypeId,
                BodyTypeId = c.BodyTypeId,
                PowerHp = c.PowerHp,
                EngineSize = c.EngineSize,
                Color = c.Color,
                Doors = c.Doors,
                Seats = c.Seats,
                ConditionId = c.ConditionId,
                Vin = c.Vin,
                ManufactureYear = c.ManufactureYear,
                BrandId = c.BrandId,
                ModelId = c.ModelId,
                AddressId = c.AddressId,
                DealerId = c.DealerId,
                CarStatusId = c.CarStatusId,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,

                PrimaryImageUrl = c.CarImages.FirstOrDefault(i => i.IsPrimary == true)?.ImageUrl
                    ?? c.CarImages.FirstOrDefault()?.ImageUrl
            }).ToList();

            return carDtos;
        }
    }
}
