using assessmentonAPI.DTO;
using assessmentonAPI.Models;
using assessmentonAPI.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class areaController : ControllerBase
    {
        private readonly areaservice res;

        public areaController(areaservice res)
        {
            this.res = res;
        }

        [HttpGet]
        [Authorize(Roles = "Tenant")]
        public async Task<IEnumerable<Area>> GetAllAreas()
        {
            return await res.GetallareaAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Tenant")]
        public async Task<ActionResult<Area>> GetAreaById(int id)
        {
            return await res.getareabyId(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Area>> AddArea([FromBody] AreaDto area)
        {
            var obj = new Area()
            {
                AreaName = area.AreaName,
                City = area.City,
                State = area.State,
                Pincode = area.Pincode
            };
            return await res.addarea(obj);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Area>> UpdateArea(int id, Area area)
        {
            return await res.updatearea(id, area);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Area>> DeleteArea(int id)
        {
            return await res.deletearea(id);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchAreas([FromQuery] string query)
        {
            var result = await res.search(query);
            return Ok(result);
        }


    }
}
