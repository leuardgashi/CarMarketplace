using CarMarketplace.Data;
using CarMarketplace.Dto;
using CarMarketplace.Models;
using CarMarketplace.Services.IdGenerator;
using CarMarketplace.Services.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;

namespace CarMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IIdGenerationService _idService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(CarDbContext context, ITokenService tokenService, IIdGenerationService idService, ILogger<AuthController> logger)
        {
            _context = context;
            _tokenService = tokenService;
            _idService = idService;
            _logger = logger;
        }


        [HttpPost]
        [Route("GetToken")]
        public IActionResult GetToken(LoginDto login)
        {
            try
            {
                if (login == null || string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid user data!"
                    });
                }

                var user = _context.Users.First(x => x.Email == login.Email);


                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(login.Password, user!.PasswordHash);

                if (!isPasswordValid)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid password!"
                    });
                }

                var role = _context.Roles.First(x => x.Id == user!.RoleId);

                var tokenString = _tokenService.GenerateToken(user!, role!.Name);

                return Ok(tokenString);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the token. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginRequest)
        {
            try
            {
                if (loginRequest == null || string.IsNullOrWhiteSpace(loginRequest.Email) || string.IsNullOrWhiteSpace(loginRequest.Password))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Email and Password are required!"
                    });
                }

                var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == loginRequest.Email);

                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The user with this email, don't exist!"
                    });
                }


                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash);

                if (!isPasswordValid)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid password. Please check your data and try again!"
                    });
                }


                if (user.IsActive == false)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The user is not active!"
                    });
                }

                if (user.IsVerified == false)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The user is not verified!"
                    });
                }

                var role = _context.Roles.FirstOrDefault(x => x.Id == user.RoleId);
                if (role == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Role not found!"
                    });
                }

                var tokenString = _tokenService.GenerateToken(user, role.Name);

                if (tokenString == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The token faild to be generated!"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Login successfully.",
                    token = tokenString,
                    user.Id,
                    user.Email,
                    user.RoleId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error during login. Please try again!"
                });
            }
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.PhoneNumber))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid user data!"
                    });
                }

                if (await _context.Users.AnyAsync(x => x.Email == request.Email))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "A user with this email already exists!"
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

                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

                var user = new User
                {
                    Id = newId,
                    FullName = request.FullName,
                    Email = request.Email,
                    PasswordHash = hashedPassword,
                    PhoneNumber = request.PhoneNumber,
                    RoleId = 3,
                    IsVerified = false,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var role = _context.Roles.FirstOrDefault(x => x.Id == user.RoleId);
                if (role == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Role not found!"
                    });
                }

                var tokenString = _tokenService.GenerateToken(user, role.Name);

                if (tokenString == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "The token faild to be generated!"
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Registration successful.",
                    token = tokenString
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new 
                {
                    Success = false,
                    Message = "Error during registration. Please try again!"
                });
            }
        }


        [HttpGet("ProtectedEndpoint")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public IActionResult ProtectedEndpoint()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            _logger.LogInformation($"User {userId} ({email}) with Role {role} accessed this endpoint at {DateTime.Now}.");

            return Ok(new
            {
                message = "You have access!",
                userId,
                email,
                role
            });
        }
    }
}
