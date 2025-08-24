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
    public class PgController : ControllerBase
    {
        private readonly PgService res;

        public PgController(PgService res)
        {
            this.res = res;
        }

        [HttpGet]
        [Authorize(Roles = "Tenant")]
        public async Task<IEnumerable<PG>> GetAllPgs()
        {
            return await res.GetallpgsAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Tenant")]
        public async Task<ActionResult<PG>> GetPgById(int id)
        {
            return await res.getpgbyId(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PG>> AddPg([FromBody] PgDto pg)
        {
            var obj = new PG
            {
                PGName = pg.PGName,
                Address = pg.Address,
                Rent = pg.Rent,
                AreaId = pg.AreaId
            };
            return await res.addpg(obj);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PG>> UpdatePg(int id, PG pG)
        {
            return await res.updatepg(id, pG);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PG>> DeletePg(int id)
        {
            return await res.deletepg(id);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchPgs([FromQuery] string query)
        {
            var result = await res.search(query);
            return Ok(result);
        }

    }
}
