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
    public class CityController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public CityController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityDto>>> GetAllCities(int page = 1, int pageSize = 10)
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

                var cities = await _context.Cities.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new CityDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        CountryId = x.CountryId,
                        PostalCode = x.PostalCode
                    }).ToListAsync();

                return Ok(cities);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the cities. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CityDto>> GetCountry(int id)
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

                var city = await _context.Cities.FindAsync(id);

                if (city == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The city with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CityDto
                {
                    Id = city.Id,
                    Name = city.Name,
                    CountryId = city.CountryId,
                    PostalCode = city.PostalCode
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the country. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCity")]
        public async Task<ActionResult<CityDto>> CreateCity([FromBody] CityRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.Name) || 
                    request.CountryId <= 0 || string.IsNullOrWhiteSpace(request.PostalCode))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid city data. The data can't be empty!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("Cities", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var country = _context.Countries.FirstOrDefault(x => x.Id == request.CountryId);

                if (country == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The country with this Id: {request.CountryId}, can't be found!"
                    });
                }

                if (_context.Cities.Any(x => x.Name == request.Name && x.CountryId == request.CountryId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"This city '{request.Name}' already exist in this country '{country.Name}'!"
                    });
                }

                var city = new City
                {
                    Id = newId,
                    Name = request.Name,
                    CountryId = request.CountryId,
                    PostalCode = request.PostalCode
                };

                _context.Cities.Add(city);
                await _context.SaveChangesAsync();

                return Ok(new CityDto
                {
                    Id = city.Id,
                    Name = city.Name,
                    CountryId = city.CountryId,
                    PostalCode = city.PostalCode
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the city. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCity/{id}")]
        public async Task<IActionResult> UpdateCity(int id, [FromBody] CityRequest request)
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

                var city = await _context.Cities.FindAsync(id);

                if (city == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The city with this Id: {id}, can't be found!"
                    });
                }

                if (string.IsNullOrWhiteSpace(request.Name) && 
                    request.CountryId <= 0 && string.IsNullOrWhiteSpace(request.PostalCode))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var country = _context.Countries.FirstOrDefault(x => x.Id == request.CountryId);

                if (!string.IsNullOrWhiteSpace(request.Name)) city.Name = request.Name;
                if (request.CountryId > 0)
                {
                    if (country == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The country with this Id: {request.CountryId}, can't be found!"
                        });
                    }

                    city.CountryId = request.CountryId;
                }
                if (!string.IsNullOrWhiteSpace(request.PostalCode)) city.PostalCode = request.PostalCode;

                if (_context.Cities.Any(x => x.Name == request.Name && x.CountryId == request.CountryId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"This city '{request.Name}' already exist in this country '{country!.Name}'!"
                    });
                }

                await _context.SaveChangesAsync();

                return Ok("The city has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the country. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCity/{id}")]
        public async Task<IActionResult> DeleteCity(int id)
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

                var city = await _context.Cities.FindAsync(id);

                if (city == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The city with this Id: {id}, can't be found!"
                    });
                }

                _context.Cities.Remove(city);
                await _context.SaveChangesAsync();

                return Ok("The city has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the city. Please try again!"
                });
            }
        }
    }
}
