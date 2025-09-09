using assessmentonAPI.DTO;
using assessmentonAPI.Models;
using assessmentonAPI.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace assessmentonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService res;

        public UserController(UserService res)
        {
            this.res = res;
        }

        [HttpGet]
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await res.GetallpgsAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(string id)
        {
            return await res.getuserbyId(id);
        }

        [HttpPost]
        public async Task<ActionResult<User>> AddUser([FromBody] UserCreateDto user)
        {
            var obj = new User
            {
                UserName = user.UserName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                Role = user.Role
            };
            return await res.adduser(obj);
        }

        [HttpPut]
        public async Task<ActionResult<User>> UpdateUser(string id, User user)
        {
            return await res.updateuser(id, user);
        }

        [HttpDelete]
        public async Task<ActionResult<User>> DeleteUser(string id)
        {
            return await res.deleteuser(id);
        }

        [HttpGet("search")]
        public async Task<IEnumerable<User>> SearchUsers([FromQuery] usersearchDto searchParams)
        {
            var result = await res.search(searchParams.UserId, searchParams.UserName, searchParams.Email, searchParams.Role);
            return result;
        }

    }
}
