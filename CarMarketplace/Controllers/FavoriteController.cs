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
    public class FavoriteController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public FavoriteController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<FavoriteDto>>> GetAllFavorites(int page = 1, int pageSize = 10)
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

                var favorites = await _context.Favorites.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new FavoriteDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        CarId = x.CarId
                    }).ToListAsync();

                return Ok(favorites);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the favorites. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<FavoriteDto>> GetFavorite(int id)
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

                var favorite = await _context.Favorites.FindAsync(id);

                if (favorite == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The favorite with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new FavoriteDto
                {
                    Id = favorite.Id,
                    UserId = favorite.UserId,
                    CarId = favorite.CarId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the favorite. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateFavorite")]
        public async Task<ActionResult<FavoriteDto>> CreateFavorite([FromBody] FavoriteRequest request)
        {
            try
            {
                if (request == null || request.UserId <= 0 || request.CarId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid favorite data. The data can't be empty!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("CarImages", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
                var car = _context.CarListings.FirstOrDefault(x => x.Id == request.CarId);

                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The user with this Id: {request.UserId}, can't be found!"
                    });
                }

                if (car == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The car with this Id: {request.CarId}, can't be found!"
                    });
                }

                if (_context.Favorites.Any(x => x.UserId == request.UserId && x.CarId == request.CarId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"This car '{car.Title}' already exist in this user '{user.FullName}'!"
                    });
                }

                var favorite = new Favorite
                {
                    Id = newId,
                    UserId= request.UserId,
                    CarId = request.CarId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();

                return Ok(new FavoriteDto
                {
                    Id = favorite.Id,
                    UserId = favorite.UserId,
                    CarId = favorite.CarId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the favorite. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateFavorite/{id}")]
        public async Task<IActionResult> UpdateFavorite(int id, [FromBody] FavoriteRequest request)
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

                var favorite = await _context.Favorites.FindAsync(id);

                if (favorite == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The favorite with this Id: {id}, can't be found!"
                    });
                }

                if (request.UserId <= 0 && request.CarId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
                var car = _context.CarListings.FirstOrDefault(x => x.Id == request.CarId);

                if (request.UserId > 0)
                {
                    if (user == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The user with this Id: {request.UserId}, can't be found!"
                        });
                    }

                    favorite.UserId = request.UserId;
                }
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

                    favorite.CarId = request.CarId;
                }

                if (_context.Favorites.Any(x => x.UserId == request.UserId && x.CarId == request.CarId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"This car '{car!.Title}' already exist in this user '{user!.FullName}'!"
                    });
                }

                await _context.SaveChangesAsync();

                return Ok("The favorite has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the favorite. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteFavorite/{id}")]
        public async Task<IActionResult> DeleteFavorite(int id)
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

                var favorite = await _context.Favorites.FindAsync(id);

                if (favorite == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The favorite with this Id: {id}, can't be found!"
                    });
                }

                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();

                return Ok("The favorite has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the favorite. Please try again!"
                });
            }
        }
    }
}
