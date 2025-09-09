using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assessmentonAPI.Repository
{
    public class arearepo : IAreas
    {
        private readonly context _context;

        public arearepo(context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Area>> getallarareas()
        {
            return await _context.areas.Include(e => e.PGs).ThenInclude(e => e.Facilities).ToListAsync();
        }

        public async Task<ActionResult<Area>> getareabyid(int id)
        {
            return await _context.areas.Include(e => e.PGs).ThenInclude(e => e.Facilities).FirstOrDefaultAsync(e => e.AreaId == id);
        }

        public async Task<ActionResult<Area>> addarea(Area area)
        {
            await _context.areas.AddAsync(area);
            _context.SaveChangesAsync();
            return area;
        }

        public async Task<ActionResult<Area>> updatearea(int id, Area area)
        {
            var res = await _context.areas.FirstOrDefaultAsync(e => e.AreaId == id);
            res.AreaId = area.AreaId;
            res.AreaName = area.AreaName;
            res.City = area.City;
            res.State = area.State;
            res.Pincode = area.Pincode;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<Area>> deletearea(int id)
        {
            var res = await _context.areas.FirstOrDefaultAsync(e => e.AreaId == id);
            _context.Remove(res);
            await _context.SaveChangesAsync();
            return res;
        }


        public async Task<IEnumerable<Area>> SearchAreasAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await _context.areas
                    .Include(e => e.PGs)
                    .ThenInclude(e => e.Facilities)
                    .ToListAsync();
            }

            searchTerm = searchTerm.ToLower();

            return await _context.areas
                .Include(e => e.PGs)
                .ThenInclude(e => e.Facilities)
                .Where(a =>
                    a.AreaName.ToLower().Contains(searchTerm) ||
                    a.City.ToLower().Contains(searchTerm) ||
                    a.State.ToLower().Contains(searchTerm) ||
                    a.Pincode.ToString().Contains(searchTerm)
                )
                .ToListAsync();
        }


    }
}
