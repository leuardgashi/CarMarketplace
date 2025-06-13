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
    public class BodyTypeController : ControllerBase
    {
        private readonly CarDbContext _context;

        public BodyTypeController(CarDbContext context) 
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<BodyTypeDto>> GetAllBodyTypes()
        {
            try
            {
                var bodyTypes = await _context.BodyTypes.Select(x => new BodyTypeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(bodyTypes);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the body types. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<BodyTypeDto>> GetBodyType(int id)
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

                var bodyType = await _context.BodyTypes.FindAsync(id);

                if (bodyType == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The body type with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new BodyTypeDto
                {
                    Id = bodyType.Id,
                    Name = bodyType.Name,
                    Description = bodyType.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the body type. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateBodyType")]
        public async Task<ActionResult<BodyTypeDto>> CreateBodyType([FromBody] BodyTypeDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid body type data. The data can't be empty!"
                    });
                }

                if (_context.BodyTypes.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This body type already exist!"
                    });
                }

                var bodyType = new BodyType
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.BodyTypes.Add(bodyType);
                await _context.SaveChangesAsync();

                return Ok(new BodyTypeDto
                {
                    Id = bodyType.Id,
                    Name = bodyType.Name,
                    Description = bodyType.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the body type. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateBodyType/{id}")]
        public async Task<IActionResult> UpdateBodyType(int id, [FromBody] BodyTypeDto request)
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

                var bodyType = await _context.BodyTypes.FindAsync(id);

                if (bodyType == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The body type with this Id: {id}, can't be found!"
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

                if (request.Id > 0) bodyType.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) bodyType.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) bodyType.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The body type has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the body type. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteBodyType/{id}")]
        public async Task<IActionResult> DeleteBodyType(int id)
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

                var bodyType = await _context.BodyTypes.FindAsync(id);

                if (bodyType == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The body type with this Id: {id}, can't be found!"
                    });
                }

                _context.BodyTypes.Remove(bodyType);
                await _context.SaveChangesAsync();

                return Ok("The body type has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the body type. Please try again!"
                });
            }
        }
    }
}
