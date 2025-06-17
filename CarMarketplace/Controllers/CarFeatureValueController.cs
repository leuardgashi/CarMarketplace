using CarMarketplace.Data;
using CarMarketplace.Dto;
using CarMarketplace.Models;
using CarMarketplace.Services.IdGenerator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;

namespace CarMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarFeatureValueController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public CarFeatureValueController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarFeatureValueDto>>> GetAllCarFeatureValues(int page = 1, int pageSize = 10)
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

                var featureValues = await _context.CarFeatureValues.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize)
                    .Select(x => new CarFeatureValueDto
                    {
                        Id = x.Id,
                        CarId = x.CarId,
                        FeatureId = x.FeatureId
                    }).ToListAsync();

                return Ok(featureValues);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car feature values. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CarFeatureValueDto>> GetCarFeatureValue(int id)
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

                var featureValue = await _context.CarFeatureValues.FindAsync(id);

                if (featureValue == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car feature value with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CarFeatureValueDto
                {
                    Id = featureValue.Id,
                    CarId= featureValue.CarId,
                    FeatureId = featureValue.FeatureId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car feature value. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCarFeatureValue")]
        public async Task<ActionResult<CarFeatureValueDto>> CreateCarFeatureValue([FromBody] CarFeatureValueRequest request)
        {
            try
            {
                if (request == null || request.CarId <= 0 || request.FeatureId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid car feature value data. The data can't be empty!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("Models", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var car = _context.CarListings.FirstOrDefault(x => x.Id == request.CarId);
                var feature = _context.CarFeatures.FirstOrDefault(x => x.Id == request.FeatureId);

                if (car == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car with this Id: {request.CarId}, can't be found!"
                    });
                }
                
                if (feature == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The feature with this Id: {request.FeatureId}, can't be found!"
                    });
                }

                if (_context.CarFeatureValues.Any(x => x.CarId == request.CarId && x.FeatureId == request.FeatureId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"This feature '{feature.Name}' already exist in this car '{car.Title}'!"
                    });
                }

                var featureValue = new CarFeatureValue
                {
                    Id = newId,
                    CarId = request.CarId,
                    FeatureId = request.FeatureId
                };

                _context.CarFeatureValues.Add(featureValue);
                await _context.SaveChangesAsync();

                return Ok(new CarFeatureValueDto
                {
                    Id = featureValue.Id,
                    CarId = featureValue.CarId,
                    FeatureId = featureValue.FeatureId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the car feature value. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCarFeatureValue/{id}")]
        public async Task<IActionResult> UpdateCarFeatureValue(int id, [FromBody] CarFeatureValueRequest request)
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

                var featureValue = await _context.CarFeatureValues.FindAsync(id);

                if (featureValue == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car feature value with this Id: {id}, can't be found!"
                    });
                }

                if (request.CarId <= 0 && request.FeatureId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var car = _context.CarListings.FirstOrDefault(x => x.Id == request.CarId);
                var feature = _context.CarFeatures.FirstOrDefault(x => x.Id == request.FeatureId);

                if (request.CarId > 0)
                {
                    if (car == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The car with this Id: {request.CarId}, can't be found!"
                        });
                    }

                    featureValue.CarId = request.CarId;
                }
                if (request.FeatureId > 0)
                {
                    if (feature == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The feature with this Id: {request.FeatureId}, can't be found!"
                        });
                    }

                    featureValue.FeatureId = request.FeatureId;
                }

                if (_context.CarFeatureValues.Any(x => x.CarId == request.CarId && x.FeatureId == request.FeatureId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"This feature '{feature!.Name}' already exist in this car '{car!.Title}'!"
                    });
                }

                await _context.SaveChangesAsync();

                return Ok("The car feature value has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the car feature value. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCarFeatureValue/{id}")]
        public async Task<IActionResult> DeleteCarFeatureValue(int id)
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

                var featureValue = await _context.CarFeatureValues.FindAsync(id);

                if (featureValue == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car feature value with this Id: {id}, can't be found!"
                    });
                }

                _context.CarFeatureValues.Remove(featureValue);
                await _context.SaveChangesAsync();

                return Ok("The car feature value has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the car feature value. Please try again!"
                });
            }
        }
    }
}
