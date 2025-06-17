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
    public class UserController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public UserController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUsers(int page = 1, int pageSize = 10)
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

                var users = await _context.Users.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new UserResponse
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        Email = x.Email,
                        PhoneNumber = x.PhoneNumber,
                        RoleId = x.RoleId,
                        IsActive = x.IsActive
                    }).ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the users. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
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

                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The user with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new UserResponse
                {
                    Id = user.Id,
                    FullName= user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    RoleId = user.RoleId,
                    IsActive = user.IsActive
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the user. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateUser")]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] UserRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.FullName) ||
                    string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || 
                    string.IsNullOrWhiteSpace(request.PhoneNumber) || request.RoleId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid user data. The data can't be empty!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("Users", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                if (_context.Users.Any(x => x.Email == request.Email))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "This email already exists!"
                    });
                }

                var role = _context.Roles.FirstOrDefault(x => x.Id == request.RoleId);
                if (role == null) 
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The role with this Id: {request.RoleId}, can't be found!"
                    });
                }

                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

                var user = new User
                {
                    Id = newId,
                    FullName = request.FullName,
                    Email = request.Email,
                    PasswordHash = hashedPassword,
                    PhoneNumber = request.PhoneNumber,
                    RoleId = request.RoleId,
                    IsVerified = false,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok(new UserResponse
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    RoleId = user.RoleId,
                    IsActive = user.IsActive
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the user. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateUser/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserRequest request)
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

                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The user with this Id: {id}, can't be found!"
                    });
                }


                if (string.IsNullOrWhiteSpace(request.FullName) &&
                    string.IsNullOrWhiteSpace(request.Email) &&
                    string.IsNullOrWhiteSpace(request.Password) &&
                    string.IsNullOrWhiteSpace(request.PhoneNumber) &&
                    request.RoleId <= 0 &&
                    request.IsActive == user.IsActive)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var role = _context.Roles.FirstOrDefault(x => x.Id == request.RoleId);

                if (!string.IsNullOrWhiteSpace(request.FullName)) user.FullName = request.FullName;
                if (!string.IsNullOrWhiteSpace(request.Email)) user.Email = request.Email;
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                }
                if (!string.IsNullOrWhiteSpace(request.PhoneNumber)) user.PhoneNumber = request.PhoneNumber;
                if (request.RoleId > 0)
                {
                    if (role == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The role with this Id: {request.RoleId}, can't be found!"
                        });
                    }

                    user.RoleId = request.RoleId;
                }
                if (request.IsActive != user.IsActive)
                {
                    user.IsActive = request.IsActive;
                }
                
                user.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();


                return Ok("The user has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the user. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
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

                var user = await _context.Users.FindAsync(id);

                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The user with this Id: {id}, can't be found!"
                    });
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return Ok("The user has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the user. Please try again!"
                });
            }
        }
    }
}
