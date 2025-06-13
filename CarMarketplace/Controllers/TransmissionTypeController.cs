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
    public class TransmissionTypeController : ControllerBase
    {
        private readonly CarDbContext _context;

        public TransmissionTypeController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<TransmissionTypeDto>> GetAllTransmissionTypes()
        {
            try
            {
                var transmissions = await _context.TransmissionTypes.Select(x => new TransmissionTypeDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();

                return Ok(transmissions);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the transmission types. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<TransmissionTypeDto>> GetTransmissionType(int id)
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

                var transmission = await _context.TransmissionTypes.FindAsync(id);

                if (transmission == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The transmission type with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new TransmissionTypeDto
                {
                    Id = transmission.Id,
                    Name = transmission.Name
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the transmission type. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateTransmissionType")]
        public async Task<ActionResult<TransmissionTypeDto>> CreateTransmissionType([FromBody] TransmissionTypeDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid transmission type data. The data can't be empty!"
                    });
                }

                if (_context.TransmissionTypes.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This transmission type already exist!"
                    });
                }

                var transmission = new TransmissionType
                {
                    Id = request.Id,
                    Name = request.Name
                };

                _context.TransmissionTypes.Add(transmission);
                await _context.SaveChangesAsync();

                return Ok(new TransmissionTypeDto
                {
                    Id = transmission.Id,
                    Name = transmission.Name
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the transmission type. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateTransmissionType/{id}")]
        public async Task<IActionResult> UpdateTransmissionType(int id, [FromBody] TransmissionTypeDto request)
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

                var transmission = await _context.TransmissionTypes.FindAsync(id);

                if (transmission == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The transmission type with this Id: {id}, can't be found!"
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

                if (request.Id > 0) transmission.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) transmission.Name = request.Name;

                await _context.SaveChangesAsync();

                return Ok("The transmission type has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the transmission type. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteTransmissionType/{id}")]
        public async Task<IActionResult> DeleteTransmissionType(int id)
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

                var transmission = await _context.TransmissionTypes.FindAsync(id);

                if (transmission == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The transmission type with this Id: {id}, can't be found!"
                    });
                }

                _context.TransmissionTypes.Remove(transmission);
                await _context.SaveChangesAsync();

                return Ok("The transmission type has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the transmission type. Please try again!"
                });
            }
        }
    }
}
