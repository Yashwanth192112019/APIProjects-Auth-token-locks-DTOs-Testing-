using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using assessmentonAPI.DTO;

namespace assessmentonAPI.Interfaces
{
    public interface IUser
    {
        Task<IEnumerable<User>> getallusers();

        Task<ActionResult<User>> getuserbyid(string id);

        Task<ActionResult<User>> adduser(User user);

        Task<ActionResult<User>> updateuser(string id, User user);

        Task<ActionResult<User>> deleteuser(string id);

        Task<IEnumerable<User>> search(string? userid, string? username, string? email, string? role);
    }
}
