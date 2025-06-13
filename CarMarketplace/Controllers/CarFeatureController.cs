using CarMarketplace.Data;
using CarMarketplace.Dto;
using CarMarketplace.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarFeatureController : ControllerBase
    {
        private readonly CarDbContext _context;

        public CarFeatureController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<CarFeatureDto>> GetAllCarFeatures()
        {
            try
            {
                var carFeatures = await _context.CarFeatures.Select(x => new CarFeatureDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(carFeatures);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car features. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CarFeatureDto>> GetCarFeature(int id)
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

                var carFeature = await _context.CarFeatures.FindAsync(id);

                if (carFeature == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car feature with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CarFeatureDto
                {
                    Id = carFeature.Id,
                    Name = carFeature.Name,
                    Description = carFeature.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car feature. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCarFeature")]
        public async Task<ActionResult<CarFeatureDto>> CreateCarFeature([FromBody] CarFeatureDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid car feature data. The data can't be empty!"
                    });
                }

                if (_context.CarFeatures.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This car feature already exist!"
                    });
                }

                var carFeature = new CarFeature
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.CarFeatures.Add(carFeature);
                await _context.SaveChangesAsync();

                return Ok(new CarFeatureDto
                {
                    Id = carFeature.Id,
                    Name = carFeature.Name,
                    Description = carFeature.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the car feature. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCarFeature/{id}")]
        public async Task<IActionResult> UpdateCarFeature(int id, [FromBody] CarFeatureDto request)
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

                var carFeature = await _context.CarFeatures.FindAsync(id);

                if (carFeature == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car feature with this Id: {id}, can't be found!"
                    });
                }

                if (request.Id <= 0 && string.IsNullOrWhiteSpace(request.Name) &&
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                if (request.Id > 0) carFeature.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) carFeature.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) carFeature.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The car feature has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the car feature. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCarFeature/{id}")]
        public async Task<IActionResult> DeleteCarFeature(int id)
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

                var carFeature = await _context.CarFeatures.FindAsync(id);

                if (carFeature == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car feature with this Id: {id}, can't be found!"
                    });
                }

                _context.CarFeatures.Remove(carFeature);
                await _context.SaveChangesAsync();

                return Ok("The car feature has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the car feature. Please try again!"
                });
            }
        }
    }
}
