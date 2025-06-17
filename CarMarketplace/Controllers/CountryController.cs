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
    public class CountryController : ControllerBase
    {
        private readonly CarDbContext _context;

        public CountryController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<CountryDto>> GetAllCountires()
        {
            try
            {
                var countries = await _context.Countries.Select(x => new CountryDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();

                return Ok(countries);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the countires. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CountryDto>> GetCountry(int id)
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

                var country = await _context.Countries.FindAsync(id);

                if (country == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The country with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CountryDto
                {
                    Id = country.Id,
                    Name = country.Name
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
        [Route("CreateCountry")]
        public async Task<ActionResult<CountryDto>> CreateCountry([FromBody] CountryDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid country data. The data can't be empty!"
                    });
                }

                if (_context.Countries.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This country already exist!"
                    });
                }

                var country = new Country
                {
                    Id = request.Id,
                    Name = request.Name
                };

                _context.Countries.Add(country);
                await _context.SaveChangesAsync();

                return Ok(new CountryDto
                {
                    Id = country.Id,
                    Name = country.Name
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new 
                {
                    Success = false,
                    Message = "Error creating the country. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCountry/{id}")]
        public async Task<IActionResult> UpdateCountry(int id, [FromBody] CountryDto request)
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

                var country = await _context.Countries.FindAsync(id);

                if (country == null) 
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The country with this Id: {id}, can't be found!"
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

                if (request.Id > 0) country.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) country.Name = request.Name;

                await _context.SaveChangesAsync();

                return Ok("The country has been updated successfully!");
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
        [Route("DeleteCountry/{id}")]
        public async Task<IActionResult> DeleteCountry(int id)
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

                var country = await _context.Countries.FindAsync(id);

                if (country == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The country with this Id: {id}, can't be found!"
                    });
                }

                _context.Countries.Remove(country);
                await _context.SaveChangesAsync();

                return Ok("The country has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the country. Please try again!"
                });
            }
        }
    }
}
