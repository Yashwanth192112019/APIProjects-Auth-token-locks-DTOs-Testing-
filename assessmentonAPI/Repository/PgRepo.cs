using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assessmentonAPI.Repository
{
    public class PgRepo : IPg
    {
        private readonly context _context;

        public PgRepo(context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PG>> getallpgs()
        {
            return await _context.pgs.Include(e => e.Facilities).ToListAsync();
        }

        public async Task<ActionResult<PG>> getPgbyid(int id)
        {
            return await _context.pgs.Include(e => e.Facilities).FirstOrDefaultAsync(e => e.PGId == id);
        }

        public async Task<ActionResult<PG>> addPg(PG pG)
        {
            await _context.pgs.AddAsync(pG);
            _context.SaveChangesAsync();
            return pG;
        }

        public async Task<ActionResult<PG>> updatepg(int id, PG pG)
        {
            var res = await _context.pgs.FirstOrDefaultAsync(e => e.PGId == id);
            res.PGId = pG.PGId;
            res.PGName = pG.PGName;
            res.AvailableFrom = pG.AvailableFrom;
            res.Address = pG.Address;
            res.Rent = pG.Rent;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<PG>> deletePg(int id)
        {
            var res = await _context.pgs.FirstOrDefaultAsync(e => e.PGId == id);
            _context.Remove(res);
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<PG>> SearchPgsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await _context.pgs
                    .Include(e => e.Facilities)
                    .ToListAsync();
            }

            searchTerm = searchTerm.ToLower();

            return await _context.pgs
                .Include(e => e.Facilities)
                .Where(a =>
                    a.Address.ToLower().Contains(searchTerm) ||
                    a.PGName.ToLower().Contains(searchTerm) ||
                    a.Rent.Equals(searchTerm) ||
                    a.PGId.Equals(searchTerm)
                )
                .ToListAsync();
        }


    }
}
