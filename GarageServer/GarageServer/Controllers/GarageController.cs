using GarageServer.DTOs;
using GarageServer.Models;
using GarageServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace GarageServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GarageController : ControllerBase
    {
        private readonly IGarageService _garageService;

        public GarageController(IGarageService garageService)
        {
            _garageService = garageService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Garage>>> GetAll()
        {
            var garages = await _garageService.GetAllGaragesAsync();
            return Ok(garages);
        }

        [HttpGet("gov-data")]
        public async Task<ActionResult<List<GarageDto>>> GetGovData()
        {
            var data = await _garageService.GetGovDataAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<SaveResponseDto>> AddGarages([FromBody] List<GarageDto> garages)
        {
            try
            {
                var result = await _garageService.AddGaragesAsync(garages);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        }
    }
}