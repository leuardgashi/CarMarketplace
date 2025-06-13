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
    public class CarImageController : ControllerBase
    {
        private readonly CarDbContext _context;

        public CarImageController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarImageDto>>> GetAllCarImages(int page = 1, int pageSize = 10)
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

                var carImages = await _context.CarImages.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new CarImageDto
                    {
                        Id = x.Id,
                        CarId = x.CarId,
                        ImageUrl = x.ImageUrl,
                        IsPrimary = x.IsPrimary
                    }).ToListAsync();

                return Ok(carImages);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car images. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<CarImageDto>> GetCarImage(int id)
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

                var carImage = await _context.CarImages.FindAsync(id);

                if (carImage == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car image with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new CarImageDto
                {
                    Id = carImage.Id,
                    CarId = carImage.CarId,
                    ImageUrl = carImage.ImageUrl,
                    IsPrimary = carImage.IsPrimary
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the car image. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCarImage")]
        public async Task<ActionResult<CarImageDto>> CreateCarImage([FromBody] CarImageDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || request.CarId <= 0 ||
                    string.IsNullOrWhiteSpace(request.ImageUrl) || request.IsPrimary == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid car image data. The data can't be empty!"
                    });
                }

                var car = _context.CarListings.FirstOrDefault(x => x.Id == request.CarId);

                if (car == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car with this Id: {request.CarId}, can't be found!"
                    });
                }

                var carImage = new CarImage
                {
                    Id = request.Id,
                    CarId = request.CarId,
                    ImageUrl = request.ImageUrl,
                    IsPrimary = request.IsPrimary,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.CarImages.Add(carImage);
                await _context.SaveChangesAsync();

                return Ok(new CarImageDto
                {
                    Id = carImage.Id,
                    CarId = carImage.CarId,
                    ImageUrl = carImage.ImageUrl,
                    IsPrimary = carImage.IsPrimary
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the car image. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCarImage/{id}")]
        public async Task<IActionResult> UpdateCarImage(int id, [FromBody] CarImageDto request)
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

                var carImage = await _context.CarImages.FindAsync(id);

                if (carImage == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car image with this Id: {id}, can't be found!"
                    });
                }

                if (request.Id <= 0 && request.CarId <= 0 &&
                    string.IsNullOrWhiteSpace(request.ImageUrl) && request.IsPrimary == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var car = _context.CarListings.FirstOrDefault(x => x.Id == request.CarId);

                if (request.Id > 0) carImage.Id = request.Id;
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

                    carImage.CarId = request.CarId;
                }
                if (!string.IsNullOrWhiteSpace(request.ImageUrl)) carImage.ImageUrl = request.ImageUrl;
                if(request.IsPrimary != null) carImage.IsPrimary = request.IsPrimary;

                carImage.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                return Ok("The car image has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the car image. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCarImage/{id}")]
        public async Task<IActionResult> DeleteCarImage(int id)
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

                var carImage = await _context.CarImages.FindAsync(id);

                if (carImage == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car image with this Id: {id}, can't be found!"
                    });
                }

                _context.CarImages.Remove(carImage);
                await _context.SaveChangesAsync();

                return Ok("The car image has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the car image. Please try again!"
                });
            }
        }
    }
}
