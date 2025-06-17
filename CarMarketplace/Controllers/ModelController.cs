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
    public class ModelController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public ModelController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<ModelDto>> GetAllModels()
        {
            try
            {
                var models = await _context.Models.Select(x => new ModelDto
                {
                    Id = x.Id,
                    BrandId = x.BrandId,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(models);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the models. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<ModelDto>> GetModel(int id)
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

                var model = await _context.Models.FindAsync(id);

                if (model == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The model with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new ModelDto
                {
                    Id = model.Id,
                    BrandId = model.BrandId,
                    Name = model.Name,
                    Description = model.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the model. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateModel")]
        public async Task<ActionResult<ModelDto>> CreateModel([FromBody] ModelRequest request)
        {
            try
            {
                if (request == null || request.BrandId <=0 ||
                    string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid model data. The data can't be empty!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("Models", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var brand = _context.Brands.FirstOrDefault(x => x.Id == request.BrandId);

                if (brand == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The brand with this Id: {request.BrandId}, can't be found!"
                    });
                }

                var model = new Model
                {
                    Id = newId,
                    BrandId = request.BrandId,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.Models.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new ModelDto
                {
                    Id = model.Id,
                    BrandId = model.BrandId,
                    Name = model.Name,
                    Description = model.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the model. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateModel/{id}")]
        public async Task<IActionResult> UpdateModel(int id, [FromBody] ModelRequest request)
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

                var model = await _context.Models.FindAsync(id);

                if (model == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The model with this Id: {id}, can't be found!"
                    });
                }

                if (request.BrandId <= 0 &&
                    string.IsNullOrWhiteSpace(request.Name) && string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var brand = _context.Brands.FirstOrDefault(x => x.Id == request.BrandId);

                if (request.BrandId > 0)
                {
                    if (brand == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The brand with this Id: {request.BrandId}, can't be found!"
                        });
                    }

                    model.BrandId = request.BrandId;
                }
                if (!string.IsNullOrWhiteSpace(request.Name)) model.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) model.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The model has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the model. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteModel/{id}")]
        public async Task<IActionResult> DeleteModel(int id)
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

                var model = await _context.Models.FindAsync(id);

                if (model == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The model with this Id: {id}, can't be found!"
                    });
                }

                _context.Models.Remove(model);
                await _context.SaveChangesAsync();

                return Ok("The model has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the model. Please try again!"
                });
            }
        }
    }
}
