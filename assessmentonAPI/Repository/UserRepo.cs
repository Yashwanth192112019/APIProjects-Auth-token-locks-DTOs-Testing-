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

        public async Task<ActionResult<User>> getuserbyid(string id)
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

        public async Task<ActionResult<User>> updateuser(string id, User user)
        {
            var res = await _context.Users.FindAsync(id);
            res.UserId = user.UserId;
            res.UserName = user.UserName;
            res.Email = user.Email;
            res.Role = user.Role;
            res.PasswordHash = user.PasswordHash;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<User>> deleteuser(string id)
        {
            var res = await _context.Users.FindAsync(id);
            _context.Remove(res);
            await _context.SaveChangesAsync();
            return res;
        }


        public async Task<IEnumerable<User>> search(string? userid, string? username, string? email, string? role)
        {
            var query = _context.Users.AsQueryable();

            if (!string .IsNullOrEmpty(userid))
                query = query.Where(u => u.UserId == userid);
            if (!string.IsNullOrEmpty(username))
                query = query.Where(u => u.UserName == username);
            if (!string.IsNullOrEmpty(email))
                query = query.Where(u => u.Email == email);
            if (!string.IsNullOrEmpty(role))
                query = query.Where(u => u.Role == role);

            return await query.ToListAsync();

        }

        
    }
}
