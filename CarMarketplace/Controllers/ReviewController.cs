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
    public class ReviewController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public ReviewController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetAllReviews(int page = 1, int pageSize = 10)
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

                var reviews = await _context.Reviews.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new ReviewDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        DealerId = x.DealerId,
                        Rating = x.Rating,
                        Comment = x.Comment
                    }).ToListAsync();

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the reviews. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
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

                var review = await _context.Reviews.FindAsync(id);

                if (review == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The review with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new ReviewDto
                {
                    Id = review.Id,
                    UserId = review.UserId,
                    DealerId = review.DealerId,
                    Rating = review.Rating,
                    Comment = review.Comment
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the review. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateReview")]
        public async Task<ActionResult<FavoriteDto>> CreateReview([FromBody] ReviewRequest request)
        {
            try
            {
                if (request == null || request.UserId <= 0 || request.DealerId <= 0 &&
                    request.Rating <= 0 || string.IsNullOrWhiteSpace(request.Comment))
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
                var dealer = _context.Dealers.FirstOrDefault(x => x.Id == request.DealerId);

                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The user with this Id: {request.UserId}, can't be found!"
                    });
                }

                if (dealer == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The dealer with this Id: {request.DealerId}, can't be found!"
                    });
                }

                var review = new Review
                {
                    Id = newId,
                    UserId = request.UserId,
                    DealerId = request.DealerId,
                    Rating = request.Rating,
                    Comment = request.Comment,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                return Ok(new ReviewDto
                {
                    Id = review.Id,
                    UserId = review.UserId,
                    DealerId = review.DealerId,
                    Rating = review.Rating,
                    Comment = review.Comment
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the review. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateReview/{id}")]
        public async Task<IActionResult> UpdateReview(int id, [FromBody] ReviewRequest request)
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

                var review = await _context.Reviews.FindAsync(id);

                if (review == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The review with this Id: {id}, can't be found!"
                    });
                }

                if (request.UserId <= 0 && request.DealerId <= 0 &&
                    request.Rating <= 0 && string.IsNullOrWhiteSpace(request.Comment))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
                var dealer = _context.Dealers.FirstOrDefault(x => x.Id == request.DealerId);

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

                    review.UserId = request.UserId;
                }
                if (request.DealerId > 0)
                {
                    if (dealer == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The dealer with this Id: {request.DealerId}, can't be found!"
                        });
                    }

                    review.DealerId = request.DealerId;
                }
                if (request.Rating > 0) review.Rating = request.Rating;
                if (!string.IsNullOrWhiteSpace(request.Comment)) review.Comment = request.Comment;

                review.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                return Ok("The review has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the review. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteReview/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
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

                var review = await _context.Reviews.FindAsync(id);

                if (review == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The review with this Id: {id}, can't be found!"
                    });
                }

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                return Ok("The review has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the review. Please try again!"
                });
            }
        }
    }
}
