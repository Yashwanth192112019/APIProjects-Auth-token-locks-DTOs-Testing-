using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.Interfaces
{
    public interface IFacility
    {
        Task<IEnumerable<Facility>> getallfacilities();

        Task<ActionResult<Facility>> getfacilitybyid(int id);

        Task<ActionResult<Facility>> addfacility(Facility facility);

        Task<ActionResult<Facility>> updatefacility(int id, Facility facility);

        Task<ActionResult<Facility>> deletefacility (int id);

        Task<IEnumerable<Facility>> SearchFacilityAsync(string searchTerm);

    }
}
