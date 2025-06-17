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
    public class AddressController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public AddressController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<AddressDto>>> GetAllAddresses(int page = 1, int pageSize = 10)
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

                var addresses = await _context.Addresses.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new AddressDto
                    {
                        Id = x.Id,
                        StreetAddress = x.StreetAddress,
                        PostalCode = x.PostalCode,
                        CityId = x.CityId
                    }).ToListAsync();

                return Ok(addresses);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the addresses. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<AddressDto>> GetAddress(int id)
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

                var address = await _context.Addresses.FindAsync(id);

                if (address == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The address with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new AddressDto
                {
                    Id = address.Id,
                    StreetAddress = address.StreetAddress,
                    PostalCode = address.PostalCode,
                    CityId = address.CityId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the address. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateAddress")]
        public async Task<ActionResult<AddressDto>> CreateAddress([FromBody] AddressRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.StreetAddress) ||
                    string.IsNullOrWhiteSpace(request.PostalCode) || request.CityId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid address data. The data can't be empty!"
                    });
                }

                if (_context.Addresses.Any(x => x.PostalCode == request.PostalCode))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This postal code already exist!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("Addresses", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var city = _context.Cities.FirstOrDefault(x => x.Id == request.CityId);

                if (city == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The city with this Id: {request.CityId}, can't be found!"
                    });
                }

                var address = new Address
                {
                    Id = newId,
                    StreetAddress = request.StreetAddress,
                    PostalCode = request.PostalCode,
                    CityId = request.CityId
                };

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                return Ok(new AddressDto
                {
                    Id = address.Id,
                    StreetAddress = address.StreetAddress,
                    PostalCode = address.PostalCode,
                    CityId = address.CityId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the address. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateAddress/{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] AddressRequest request)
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

                var address = await _context.Addresses.FindAsync(id);

                if (address == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The address with this Id: {id}, can't be found!"
                    });
                }

                if (string.IsNullOrWhiteSpace(request.StreetAddress) ||
                    string.IsNullOrWhiteSpace(request.PostalCode) && request.CityId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var city = _context.Cities.FirstOrDefault(x => x.Id == request.CityId);

                if (!string.IsNullOrWhiteSpace(request.StreetAddress)) address.StreetAddress = request.StreetAddress;
                if (!string.IsNullOrWhiteSpace(request.PostalCode)) address.PostalCode = request.PostalCode;
                if (request.CityId > 0)
                {
                    if (city == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The city with this Id: {request.CityId}, can't be found!"
                        });
                    }

                    address.CityId = request.CityId;
                }

                await _context.SaveChangesAsync();

                return Ok("The address has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the address. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteAddress/{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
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

                var address = await _context.Addresses.FindAsync(id);

                if (address == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The address with this Id: {id}, can't be found!"
                    });
                }

                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();

                return Ok("The address has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the address. Please try again!"
                });
            }
        }
    }
}
