using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;

namespace assessmentonAPI.services
{
    public class areaservice
    {
        private readonly IAreas rep;

        public areaservice(IAreas rep)
        {
            this.rep = rep;
        }

        public async Task<IEnumerable<Area>> GetallareaAsync()
        {
            return await rep.getallarareas();
        }

        public async Task<ActionResult<Area>> getareabyId(int id)
        {
            return await rep.getareabyid(id);
        }

        public async Task<ActionResult<Area>> updatearea(int id, Area area)
        {
            return await rep.updatearea(id, area);
        }

        public async Task<ActionResult<Area>> addarea(Area area)
        {
            return await rep.addarea(area);
        }

        public async Task<ActionResult<Area>> deletearea(int id)
        {
            return await rep.deletearea(id);
        }

        public async Task<IEnumerable<Area>> search(string searchterm)
        {
            return await rep.SearchAreasAsync(searchterm);
        }


    }
}
