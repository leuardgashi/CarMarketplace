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
    public class RoleController : ControllerBase
    {
        private readonly CarDbContext _context;

        public RoleController (CarDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<RoleDto>> GetAllRoles()
        {
            try
            {
                var roles = await _context.Roles.Select(x => new RoleDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).ToListAsync();

                return Ok(roles);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the roles. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<RoleDto>> GetRole(int id)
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

                var role = await _context.Roles.FindAsync(id);

                if (role == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The role with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new RoleDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the role. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateRole")]
        public async Task<ActionResult<RoleDto>> CreateRole([FromBody] RoleDto request)
        {
            try
            {
                if (request == null || request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Description))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid role data. The data can't be empty!"
                    });
                }

                if (_context.Roles.Any(x => x.Name == request.Name))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This role already exist!"
                    });
                }

                var role = new Role
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description
                };

                _context.Roles.Add(role);
                await _context.SaveChangesAsync();

                return Ok(new RoleDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the role. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateRole/{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleDto request)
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

                var role = await _context.Roles.FindAsync(id);

                if (role == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The role with this Id: {id}, can't be found!"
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

                if (request.Id > 0) role.Id = request.Id;
                if (!string.IsNullOrWhiteSpace(request.Name)) role.Name = request.Name;
                if (!string.IsNullOrWhiteSpace(request.Description)) role.Description = request.Description;

                await _context.SaveChangesAsync();

                return Ok("The role has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the role. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteRole/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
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

                var role = await _context.Roles.FindAsync(id);

                if (role == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The role with this Id: {id}, can't be found!"
                    });
                }

                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();

                return Ok("The role has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the role. Please try again!"
                });
            }
        }
    }
}
