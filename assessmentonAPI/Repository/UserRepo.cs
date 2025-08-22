using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assessmentonAPI.Repository
{
    public class UserRepo : IUser
    {
        private readonly context _context;

        public UserRepo(context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> getallusers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<ActionResult<User>> getuserbyid(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        private async Task<string> GenerateUserIdAsync()
        {
            var lastUser = await _context.Users
                .OrderByDescending(u => u.UserId)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastUser != null)
            {
                nextNumber = int.Parse(lastUser.UserId.Substring(1)) + 1;
            }

            return $"U{nextNumber:D3}";
        }

        public async Task<ActionResult<User>> adduser(User user)
        {
            user.UserId = await GenerateUserIdAsync();

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync(); 

            return user;
        }

        public async Task<ActionResult<User>> updateuser(int id, User user)
        {
            var res = await _context.Users.FindAsync(id);
            res.UserId = user.UserId;
            res.UserName = user.UserName;
            res.Email = user.Email;
            res.Role = user.Role;
            res.PasswordHash = user.PasswordHash;
            return res;
        }

        public async Task<ActionResult<User>> deleteuser(int id)
        {
            var res = await _context.Users.FindAsync(id);
            _context.Remove(res);
            return res;
        }
    }
}
