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
    public class DealerController : ControllerBase
    {
        private readonly CarDbContext _context;
        private readonly IIdGenerationService _idService;

        public DealerController(CarDbContext context, IIdGenerationService idService)
        {
            _context = context;
            _idService = idService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<DealerDto>>> GetAllDealers(int page = 1, int pageSize = 10)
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

                var dealers = await _context.Dealers.AsNoTracking().OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).
                    Select(x => new DealerResponse
                    {
                        Id = x.Id,
                        CompanyName = x.CompanyName,
                        Description = x.Description,
                        DealerImage = x.DealerImage,
                        Website = x.Website,
                        PhoneNumber = x.PhoneNumber,
                        AddressId = x.AddressId,
                        TaxId = x.TaxId,
                        UserId = x.UserId
                    }).ToListAsync();

                return Ok(dealers);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the dealers. Please try again!"
                });
            }
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<DealerDto>> GetDealer(int id)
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

                var dealer = await _context.Dealers.FindAsync(id);

                if (dealer == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The dealer with this Id: {id}, can't be found!"
                    });
                }

                return Ok(new DealerResponse
                {
                    Id = dealer.Id,
                    CompanyName = dealer.CompanyName,
                    Description = dealer.Description,
                    DealerImage = dealer.DealerImage,
                    Website = dealer.Website,
                    PhoneNumber = dealer.PhoneNumber,
                    AddressId = dealer.AddressId,
                    TaxId = dealer.TaxId,
                    UserId = dealer.UserId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error getting the dealer. Please try again!"
                });
            }
        }


        [HttpPost]
        [Route("CreateDealer")]
        public async Task<ActionResult<DealerDto>> CreateDealer([FromBody] DealerRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.CompanyName) ||
                    string.IsNullOrWhiteSpace(request.Description) || string.IsNullOrWhiteSpace(request.Website) ||
                    string.IsNullOrWhiteSpace(request.PhoneNumber) || request.AddressId <= 0 || request.UserId <= 0 ||
                    string.IsNullOrWhiteSpace(request.TaxId))
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Invalid dealer data. The data can't be empty!"
                    });
                }

                var newId = await _idService.GetNextIdAsync("Dealers", "Id");

                if (newId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "Failed to generate a new ID!"
                    });
                }

                var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
                var address = _context.Addresses.FirstOrDefault(x => x.Id == request.AddressId);

                if (user == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The user with this Id: {request.UserId}, can't be found!"
                    });
                }

                if (address == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The address with this Id: {request.AddressId}, can't be found!"
                    });
                }

                var dealer = new Dealer
                {
                    Id = newId,
                    CompanyName = request.CompanyName,
                    Description = request.Description,
                    Website = request.Website,
                    PhoneNumber = request.PhoneNumber,
                    AddressId = request.AddressId,
                    TaxId = request.TaxId,
                    UserId = request.UserId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Dealers.Add(dealer);
                await _context.SaveChangesAsync();

                return Ok(new DealerResponse
                {
                    Id = dealer.Id,
                    CompanyName = dealer.CompanyName,
                    Description = dealer.Description,
                    Website = dealer.Website,
                    PhoneNumber = dealer.PhoneNumber,
                    AddressId = dealer.AddressId,
                    TaxId= dealer.TaxId,
                    UserId = dealer.UserId
                });
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error creating the dealer. Please try again!"
                });
            }
        }


        [HttpPut]
        [Route("UpdateDealer/{id}")]
        public async Task<IActionResult> UpdateDealer(int id, [FromBody] DealerRequest request)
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

                var dealer = await _context.Dealers.FindAsync(id);

                if (dealer == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The dealer with this Id: {id}, can't be found!"
                    });
                }

                if (string.IsNullOrWhiteSpace(request.CompanyName) ||
                    string.IsNullOrWhiteSpace(request.Description) && string.IsNullOrWhiteSpace(request.Website) &&
                    string.IsNullOrWhiteSpace(request.PhoneNumber) && request.AddressId <= 0 &&
                    string.IsNullOrWhiteSpace(request.TaxId) && request.UserId <= 0)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = "At least one field must be provided for an update!"
                    });
                }

                var user = _context.Users.FirstOrDefault(x => x.Id == request.UserId);
                var address = _context.Addresses.FirstOrDefault(x => x.Id == request.AddressId);

                if (!string.IsNullOrWhiteSpace(request.CompanyName)) dealer.CompanyName = request.CompanyName;
                if (!string.IsNullOrWhiteSpace(request.Description)) dealer.Description = request.Description;
                if (!string.IsNullOrWhiteSpace(request.Website)) dealer.Website = request.Website;
                if (!string.IsNullOrWhiteSpace(request.PhoneNumber)) dealer.PhoneNumber = request.PhoneNumber;
                if (request.AddressId > 0)
                {
                    if (address == null)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = $"The address with this Id: {request.AddressId}, can't be found!"
                        });
                    }

                    dealer.AddressId = request.AddressId;
                }
                if (!string.IsNullOrWhiteSpace(request.TaxId)) dealer.TaxId = request.TaxId;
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

                    dealer.UserId = request.UserId;
                }

                dealer.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                return Ok("The dealer has been updated successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error updating the dealer. Please try again!"
                });
            }
        }


        [HttpDelete]
        [Route("DeleteDealer/{id}")]
        public async Task<IActionResult> DeleteDealer(int id)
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

                var dealer = await _context.Dealers.FindAsync(id);

                if (dealer == null)
                {
                    return Ok(new
                    {
                        Success = false,
                        Message = $"The dealer with this Id: {id}, can't be found!"
                    });
                }

                _context.Dealers.Remove(dealer);
                await _context.SaveChangesAsync();

                return Ok("The dealer has been deleted successfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + "! " + ex.Source + "! " + new
                {
                    Success = false,
                    Message = "Error deleting the dealer. Please try again!"
                });
            }
        }
    }
}
