using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.Interfaces
{
    public interface IUser
    {
        Task<IEnumerable<User>> getallusers();

        Task<ActionResult<User>> getuserbyid(int id);

        Task<ActionResult<User>> adduser(User user);

        Task<ActionResult<User>> updateuser(int id, User user);

        Task<ActionResult<User>> deleteuser(int id);
    }
}
