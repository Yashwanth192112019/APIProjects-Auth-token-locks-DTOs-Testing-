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
    public class FacilityController : ControllerBase
    {
        private readonly FacilityService res;

        public FacilityController(FacilityService res)
        {
            this.res = res;
        }

        [HttpGet]
        [Authorize(Roles = "Tenant")]
        public async Task<IEnumerable<Facility>> GetAllFacility()
        {
            return await res.GetallfacAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Tenant")]
        public async Task<ActionResult<Facility>> GetFacilityById(int id)
        {
            return await res.getfacbyId(id);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<Facility>> AddFacility([FromBody] FacilityDto facility)
        {
            var obj = new Facility
            {
                FacilityName = facility.FacilityName,
                Description = facility.Description,
                IsAvailable = facility.IsAvailable,
                ExtraCost = facility.ExtraCost,
                PGId = facility.PGId
            };
            return await res.addfacility(obj);
        }

        [HttpPut]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<Facility>> UpdateFacility(int id, Facility facility)
        {
            return await res.updatefacility(id, facility);
        }

        [HttpDelete]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult<Facility>> DeleteFacility(int id)
        {
            return await res.deletefacility(id);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchFacility([FromQuery] string query)
        {
            var result = await res.search(query);
            return Ok(result);
        }

    }
}
