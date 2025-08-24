using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using assessmentonAPI.DTO;

namespace assessmentonAPI.Interfaces
{
    public interface IUser
    {
        Task<IEnumerable<User>> getallusers();

        Task<ActionResult<User>> getuserbyid(int id);

        Task<ActionResult<User>> adduser(User user);

        Task<ActionResult<User>> updateuser(int id, User user);

        Task<ActionResult<User>> deleteuser(int id);

        Task<IEnumerable<User>> search(string? userid, string? username, string? email, string? role);
    }
}
