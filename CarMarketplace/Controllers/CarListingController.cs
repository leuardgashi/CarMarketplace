using CarMarketplace.Data;
using CarMarketplace.Dto;
using CarMarketplace.Models;
using CarMarketplace.Services.IdGenerator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarListingController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public CarListingController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarListingDto>>> GetAllCarListings(int page = 1, int pageSize = 10)
        {
            try
            {
                if (page < 1 || pageSize < 1)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Page and Page Size must be greater than 0!"
                    });
                }

                var car = await _context.CarListings.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new CarListingDto
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Description = x.Description,
                        UserId = x.UserId,
                        Price = x.Price,
                        Currency = x.Currency,
                        MileageKm = x.MileageKm,
                        FirstRegistrationDate = x.FirstRegistrationDate,
                        RegistrationExpiryDate = x.RegistrationExpiryDate,
                        FuelTypeId = x.FuelTypeId,
                        TransmissionTypeId = x.TransmissionTypeId,
                        BodyTypeId = x.BodyTypeId,
                        PowerHp = x.PowerHp,
                        EngineSize = x.EngineSize,
                        Color = x.Color,
                        Doors = x.Doors,
                        Seats = x.Seats,
                        ConditionId = x.ConditionId,
                        Vin = x.Vin,
                        ManufactureYear = x.ManufactureYear,
                        BrandId = x.BrandId,
                        ModelId = x.ModelId,
                        AddressId = x.AddressId,
                        DealerId = x.DealerId,
                        CarStatusId = x.CarStatusId,
                        IsActive = x.IsActive,
                        CreatedAt = x.CreatedAt,
                        UpdatedAt = x.UpdatedAt
                    }).ToListAsync();

                return Ok(car);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car listings. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CarListingDto>> GetCarListing(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The Id is not valid!"
                    });
                }

                var car = await _context.CarListings.FirstOrDefaultAsync(x => x.Id == id);

                if (car == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CarListingDto
                {
                    Id = car.Id,
                    Title = car.Title,
                    Description = car.Description,
                    UserId = car.UserId,
                    Price = car.Price,
                    Currency = car.Currency,
                    MileageKm = car.MileageKm,
                    FirstRegistrationDate = car.FirstRegistrationDate,
                    RegistrationExpiryDate = car.RegistrationExpiryDate,
                    FuelTypeId = car.FuelTypeId,
                    TransmissionTypeId = car.TransmissionTypeId,
                    BodyTypeId = car.BodyTypeId,
                    PowerHp = car.PowerHp,
                    EngineSize = car.EngineSize,
                    Color = car.Color,
                    Doors = car.Doors,
                    Seats = car.Seats,
                    ConditionId = car.ConditionId,
                    Vin = car.Vin,
                    ManufactureYear = car.ManufactureYear,
                    BrandId = car.BrandId,
                    ModelId = car.ModelId,
                    AddressId = car.AddressId,
                    DealerId = car.DealerId,
                    CarStatusId = car.CarStatusId,
                    IsActive = car.IsActive,
                    CreatedAt = car.CreatedAt,
                    UpdatedAt = car.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car listing. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCarListing")]
        public async Task<ActionResult<CarListingDto>> CreateCarListing([FromBody] CarListingRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Title) || 
                    string.IsNullOrWhiteSpace(request.Vin) || request.UserId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid car listing data. The data can't be empty!"
                    });
                }

                if (_context.CarListings.Any(x => x.Vin == request.Vin))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This VIN already exists!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("CarListings", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var car = new CarListing
                {
                    Id = newId,
                    Title = request.Title,
                    Description = request.Description,
                    UserId = request.UserId,
                    Price = request.Price,
                    Currency = request.Currency,
                    MileageKm = request.MileageKm,
                    FirstRegistrationDate = request.FirstRegistrationDate,
                    RegistrationExpiryDate = request.RegistrationExpiryDate,
                    FuelTypeId = request.FuelTypeId,
                    TransmissionTypeId = request.TransmissionTypeId,
                    BodyTypeId = request.BodyTypeId,
                    PowerHp = request.PowerHp,
                    EngineSize = request.EngineSize,
                    Color = request.Color,
                    Doors = request.Doors,
                    Seats = request.Seats,
                    ConditionId = request.ConditionId,
                    Vin = request.Vin,
                    ManufactureYear = request.ManufactureYear,
                    BrandId = request.BrandId,
                    ModelId = request.ModelId,
                    AddressId = request.AddressId,
                    DealerId = request.DealerId,
                    CarStatusId = request.CarStatusId,
                    IsActive = request.IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.CarListings.Add(car);
                await _context.SaveChangesAsync();

                return Ok(new CarListingDto
                {
                    Id = car.Id,
                    Title = car.Title,
                    Description = car.Description,
                    UserId = car.UserId,
                    Price = car.Price,
                    Currency = car.Currency,
                    MileageKm = car.MileageKm,
                    FirstRegistrationDate = car.FirstRegistrationDate,
                    RegistrationExpiryDate = car.RegistrationExpiryDate,
                    FuelTypeId = car.FuelTypeId,
                    TransmissionTypeId = car.TransmissionTypeId,
                    BodyTypeId = car.BodyTypeId,
                    PowerHp = car.PowerHp,
                    EngineSize = car.EngineSize,
                    Color = car.Color,
                    Doors = car.Doors,
                    Seats = car.Seats,
                    ConditionId = car.ConditionId,
                    Vin = car.Vin,
                    ManufactureYear = car.ManufactureYear,
                    BrandId = car.BrandId,
                    ModelId = car.ModelId,
                    AddressId = car.AddressId,
                    DealerId = car.DealerId,
                    CarStatusId = car.CarStatusId,
                    IsActive = car.IsActive,
                    CreatedAt = car.CreatedAt,
                    UpdatedAt = car.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the car listing. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCarListings/{id}")]
        public async Task<IActionResult> UpdateCarListing(int id, [FromBody] CarListingRequest request)
        {
            try
            {
                if (id <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The Id is not valid!"
                    });
                }

                var car = await _context.CarListings.FindAsync(id);
                if (car == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car listing with this Id: {id}, can't be found!"
                    });
                }

                if (string.IsNullOrWhiteSpace(request.Title) &&
                    string.IsNullOrWhiteSpace(request.Vin) && request.UserId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                if (!string.IsNullOrWhiteSpace(request.Title)) car.Title = request.Title;
                if (string.IsNullOrWhiteSpace(request.Vin)) car.Vin = request.Vin;
                if (request.UserId > 0) car.UserId = request.UserId;

                car.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();


                return Ok("The car listing has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the car listing. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCarListing/{id}")]
        public async Task<IActionResult> DeleteCarListing(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The Id is not valid!"
                    });
                }

                var car = await _context.CarListings.FindAsync(id);

                if (car == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car listing with this Id: {id}, can't be found!"
                    });
                }

                _context.CarListings.Remove(car);
                await _context.SaveChangesAsync();

                return Ok("The car listing has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the car listing. Please try again!"
                });
            }
        }
    }
}
