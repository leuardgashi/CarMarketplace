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
    public class FuelTypeController : ControllerBase
    {
        private readonly CarDbContext _context;

        public FuelTypeController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<FuelTypeDto>> GetAllFuelTypes()
        {
            try
            {
                var fuelTypes = await _context.FuelTypes.Select(x => new FuelTypeDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();

                return Ok(fuelTypes);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the fuel types. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<FuelTypeDto>> GetFuelType(int id)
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

                var fuelType = await _context.FuelTypes.FindAsync(id);

                if (fuelType == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The fuel type with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new FuelTypeDto
                {
                    Id = fuelType.Id,
                    Name = fuelType.Name
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the fuel type. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateFuelType")]
        public async Task<ActionResult<FuelTypeDto>> CreateFuelType([FromBody] FuelTypeDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid fuel type data. The data can't be empty!"
                    });
                }

                if (_context.FuelTypes.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This fuel type already exist!"
                    });
                }

                var fuelType = new FuelType
                {
                    Id = request.Id,
                    Name = request.Name
                };

                _context.FuelTypes.Add(fuelType);
                await _context.SaveChangesAsync();

                return Ok(new FuelTypeDto
                {
                    Id = fuelType.Id,
                    Name = fuelType.Name
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the fuel type. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateFuelType/{id}")]
        public async Task<IActionResult> UpdateFuelType(int id, [FromBody] FuelTypeDto request)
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

                var fuelType = await _context.FuelTypes.FindAsync(id);

                if (fuelType == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The fuel type with this Id: {id}, can't be found!"
                    });
                }

                if (request.Id <= 0 &&
                    string.IsNullOrWhiteSpace(request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                if (request.Id > 0) fuelType.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) fuelType.Name = request.Name;

                await _context.SaveChangesAsync();

                return Ok("The fuel type has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the fuel type. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteFuelType/{id}")]
        public async Task<IActionResult> DeleteFuelType(int id)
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

                var fuelType = await _context.FuelTypes.FindAsync(id);

                if (fuelType == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The fuel type with this Id: {id}, can't be found!"
                    });
                }

                _context.FuelTypes.Remove(fuelType);
                await _context.SaveChangesAsync();

                return Ok("The fuel type has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the fuel type. Please try again!"
                });
            }
        }
    }
}
