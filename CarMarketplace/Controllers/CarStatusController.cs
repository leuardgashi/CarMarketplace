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
    public class CarStatusController : ControllerBase
    {
        private readonly CarDbContext _context;

        public CarStatusController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<CarStatusDto>> GetAllCarStatuses()
        {
            try
            {
                var carStatuses = await _context.CarStatuses.Select(x => new CarStatusDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(carStatuses);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car statuses. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CarStatusDto>> GetCarStatus(int id)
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

                var carStatus = await _context.CarStatuses.FindAsync(id);

                if (carStatus == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car status with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CarStatusDto
                {
                    Id = carStatus.Id,
                    Name = carStatus.Name,
                    Description = carStatus.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car status. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCarStatus")]
        public async Task<ActionResult<CarStatusDto>> CreateCarStatus([FromBody] CarStatusDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid car status data. The data can't be empty!"
                    });
                }

                if (_context.CarStatuses.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This car status already exist!"
                    });
                }

                var carStatus = new CarStatus
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.CarStatuses.Add(carStatus);
                await _context.SaveChangesAsync();

                return Ok(new CarStatusDto
                {
                    Id = carStatus.Id,
                    Name = carStatus.Name,
                    Description = carStatus.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the car status. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCarStatus/{id}")]
        public async Task<IActionResult> UpdateCarStatus(int id, [FromBody] CarStatusDto request)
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

                var carStatus = await _context.CarStatuses.FindAsync(id);

                if (carStatus == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car status with this Id: {id}, can't be found!"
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

                if (request.Id > 0) carStatus.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) carStatus.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) carStatus.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The car status has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the car status. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCarStatus/{id}")]
        public async Task<IActionResult> DeleteCarStatus(int id)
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

                var carStatus = await _context.CarStatuses.FindAsync(id);

                if (carStatus == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car status with this Id: {id}, can't be found!"
                    });
                }

                _context.CarStatuses.Remove(carStatus);
                await _context.SaveChangesAsync();

                return Ok("The car status has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the car status. Please try again!"
                });
            }
        }
    }
}
