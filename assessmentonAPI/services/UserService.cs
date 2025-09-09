using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace assessmentonAPI.services
{
    public class UserService
    {
        private readonly IUser rep;

        public UserService(IUser rep)
        {
            this.rep = rep;
        }

        public async Task<IEnumerable<User>> GetallpgsAsync()
        {
            return await rep.getallusers();
        }

        public async Task<ActionResult<User>> getuserbyId(string id)
        {
            return await rep.getuserbyid(id);
        }

        public async Task<ActionResult<User>> updateuser(string id, User user)
        {
            return await rep.updateuser(id, user);
        }

        public async Task<ActionResult<User>> adduser(User user)
        {
            return await rep.adduser(user);
        }

        public async Task<ActionResult<User>> deleteuser(string id)
        {
            return await rep.deleteuser(id);
        }


        public async Task<IEnumerable<User>> search(string? userid, string? username, string? email, string? role)
        {
            return await rep.search(userid, username, email, role); 
        }
    }
}
