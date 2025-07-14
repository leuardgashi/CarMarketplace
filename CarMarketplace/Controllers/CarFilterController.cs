using CarMarketplace.Dto;
using CarMarketplace.Services.CarService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarFilterController : ControllerBase
    {
        private readonly ICarListingService _carListingService;

        public CarFilterController(ICarListingService carListingService)
        {
            _carListingService = carListingService;
        }

        [HttpPost("Filter")]
        public async Task<IActionResult> Filter([FromBody] CarFilterDto filter)
        {
            var cars = await _carListingService.FilterCarListingsAsync(filter);
            return Ok(new { Success = true, Data = cars });
        }
    }
}
