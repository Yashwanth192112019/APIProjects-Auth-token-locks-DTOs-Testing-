using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.services
{
    public class FacilityService
    {
        private readonly IFacility rep;

        public FacilityService(IFacility rep)
        {
            this.rep = rep;
        }

        public async Task<IEnumerable<Facility>> GetallfacAsync()
        {
            return await rep.getallfacilities();
        }

        public async Task<ActionResult<Facility>> getfacbyId(int id)
        {
            return await rep.getfacilitybyid(id);
        }

        public async Task<ActionResult<Facility>> updatefacility(int id, Facility facility)
        {
            return await rep.updatefacility(id, facility);
        }

        public async Task<ActionResult<Facility>> addfacility(Facility facility)
        {
            return await rep.addfacility(facility);
        }

        public async Task<ActionResult<Facility>> deletefacility(int id)
        {
            return await rep.deletefacility(id);
        }


        public async Task<IEnumerable<Facility>> search(string searchterm)
        {
            return await rep.SearchFacilityAsync(searchterm);
        }
    }
}
