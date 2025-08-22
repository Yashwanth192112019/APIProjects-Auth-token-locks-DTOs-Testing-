using assessmentonAPI.DTO;
using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assessmentonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly context _con;
        private readonly ITokenGenerate _tokenService;
        public TokenController(context con, ITokenGenerate tokenService)
        {
            _con = con;
            _tokenService = tokenService;
        }
        [HttpPost]
        public async Task<IActionResult> Post(UserDto login)
        {
            if (login != null && !string.IsNullOrEmpty(login.UserName) &&
            !string.IsNullOrEmpty(login.Role))
            {
                var user = await GetUser(login.UserName, login.Role);
                if (user != null)
                {
                    var token = _tokenService.GenerateToken(user);

                    return Ok(new { token });

                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            else
            {
                return BadRequest("Invalid request data");
            }
        }
        private async Task<User> GetUser(string username, string role)
        {
            return await _con.Users.FirstOrDefaultAsync(u => u.UserName == username &&
            u.Role == role) ?? new Models.User();
        }
    }
}
