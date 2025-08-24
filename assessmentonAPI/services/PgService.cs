using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.services
{
    public class PgService
    {
        private readonly IPg rep;

        public PgService(IPg rep)
        {
            this.rep = rep;
        }

        public async Task<IEnumerable<PG>> GetallpgsAsync()
        {
            return await rep.getallpgs();
        }

        public async Task<ActionResult<PG>> getpgbyId(int id)
        {
            return await rep.getPgbyid(id);
        }

        public async Task<ActionResult<PG>> updatepg(int id, PG pG)
        {
            return await rep.updatepg(id, pG);
        }

        public async Task<ActionResult<PG>> addpg(PG pG)
        {
            return await rep.addPg(pG);
        }

        public async Task<ActionResult<PG>> deletepg(int id)
        {
            return await rep.deletePg(id);
        }

        public async Task<IEnumerable<PG>> search(string searchterm)
        {
            return await rep.SearchPgsAsync(searchterm);
        }

    }
}
