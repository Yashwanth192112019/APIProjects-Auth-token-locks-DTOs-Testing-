using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.Interfaces
{
    public interface IAreas
    {
        Task<IEnumerable<Area>> getallarareas();

        Task<ActionResult<Area>> getareabyid(int id);

        Task<ActionResult<Area>> addarea(Area area);

        Task<ActionResult<Area>> updatearea(int id, Area area);

        Task<ActionResult<Area>> deletearea(int id);

        Task<IEnumerable<Area>> SearchAreasAsync(string searchTerm);
    }
}
