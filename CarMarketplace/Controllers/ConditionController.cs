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
    public class ConditionController : ControllerBase
    {
        private readonly CarDbContext _context;

        public ConditionController(CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<ConditionDto>> GetAllConditiona()
        {
            try
            {
                var conditions = await _context.Conditions.Select(x => new ConditionDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(conditions);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the conditions. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<ConditionDto>> GetCondition(int id)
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

                var condition = await _context.Conditions.FindAsync(id);

                if (condition == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The condition with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new ConditionDto
                {
                    Id = condition.Id,
                    Name = condition.Name,
                    Description = condition.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the condition. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateCondition")]
        public async Task<ActionResult<ConditionDto>> CreateCondition([FromBody] ConditionDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid condition data. The data can't be empty!"
                    });
                }

                if (_context.Conditions.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This condition already exist!"
                    });
                }

                var conditon = new Condition
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.Conditions.Add(conditon);
                await _context.SaveChangesAsync();

                return Ok(new ConditionDto
                {
                    Id = conditon.Id,
                    Name = conditon.Name,
                    Description = conditon.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the condition. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateCondition/{id}")]
        public async Task<IActionResult> UpdateCondition(int id, [FromBody] ConditionDto request)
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

                var condition = await _context.Conditions.FindAsync(id);

                if (condition == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The condition with this Id: {id}, can't be found!"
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

                if (request.Id > 0) condition.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) condition.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) condition.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The condition has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the condition. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteCondition/{id}")]
        public async Task<IActionResult> DeleteCondition(int id)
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

                var condition = await _context.Conditions.FindAsync(id);

                if (condition == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The condition with this Id: {id}, can't be found!"
                    });
                }

                _context.Conditions.Remove(condition);
                await _context.SaveChangesAsync();

                return Ok("The condition has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the condition. Please try again!"
                });
            }
        }
    }
}
