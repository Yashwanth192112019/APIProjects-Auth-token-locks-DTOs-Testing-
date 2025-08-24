using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.Interfaces
{
    public interface IPg
    {
        Task<IEnumerable<PG>> getallpgs();

        Task<ActionResult<PG>> getPgbyid(int id);

        Task<ActionResult<PG>> addPg(PG pG);

        Task<ActionResult<PG>> updatepg(int id, PG pG);

        Task<ActionResult<PG>> deletePg(int id);

        Task<IEnumerable<PG>> SearchPgsAsync(string searchTerm);

    }
}
