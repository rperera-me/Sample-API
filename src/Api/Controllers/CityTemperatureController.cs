using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityTemperatureController(ICityTemperatureQueryHandler weatherQueryService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CityTemperatureDto>>> GetAll(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            if (page < 1 || pageSize is < 1 or > 100)
                return BadRequest("page must be >= 1 and pageSize must be between 1 and 100.");

            return Ok(await weatherQueryService.GetAllAsync(page, pageSize));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CityTemperatureDto>> GetById(int id)
            => Ok(await weatherQueryService.GetByIdAsync(id));
    }
}
