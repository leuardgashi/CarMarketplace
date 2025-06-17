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
    public class BrandController : ControllerBase
    {
        private readonly CarDbContext _context;

        public BrandController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<BrandDto>> GetAllBrands()
        {
            try
            {
                var brands = await _context.Brands.Select(x => new BrandDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(brands);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the brands. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<BrandDto>> GetBrand(int id)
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

                var brand = await _context.Brands.FindAsync(id);

                if (brand == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The brand with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new BrandDto
                {
                    Id = brand.Id,
                    Name = brand.Name,
                    Description = brand.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the brand. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateBrand")]
        public async Task<ActionResult<BrandDto>> CreateBrand([FromBody] BrandDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid brand data. The data can't be empty!"
                    });
                }

                if (_context.Brands.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This brand already exist!"
                    });
                }

                var brand = new Brand
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.Brands.Add(brand);
                await _context.SaveChangesAsync();

                return Ok(new BrandDto
                {
                    Id = brand.Id,
                    Name = brand.Name,
                    Description = brand.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the brand. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateBrand/{id}")]
        public async Task<IActionResult> UpdateBrand(int id, [FromBody] BrandDto request)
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

                var brand = await _context.Brands.FindAsync(id);

                if (brand == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The brand with this Id: {id}, can't be found!"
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

                if (request.Id > 0) brand.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) brand.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) brand.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The brand has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the brand. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteBrand/{id}")]
        public async Task<IActionResult> DeleteBrand(int id)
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

                var brand = await _context.Brands.FindAsync(id);

                if (brand == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The brand with this Id: {id}, can't be found!"
                    });
                }

                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();

                return Ok("The brand has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the brand. Please try again!"
                });
            }
        }
    }
}
