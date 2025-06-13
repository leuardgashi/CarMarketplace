using CarMarketplace.Data;
using CarMarketplace.Dto;
using CarMarketplace.Models;
using CarMarketplace.Services.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace CarMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(CarDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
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
                        Message = $"The user with this email: {loginRequest.Email}, can't be found!"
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
    }
}
