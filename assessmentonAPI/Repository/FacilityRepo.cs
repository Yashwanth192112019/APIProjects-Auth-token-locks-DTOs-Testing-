using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assessmentonAPI.Repository
{
    public class FacilityRepo : IFacility
    {
        private readonly context _context;

        public FacilityRepo(context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Facility>> getallfacilities()
        {
            return await _context.Facilities.Include(e => e.PG).ThenInclude(e => e.Area).ToListAsync();
        }

        public async Task<ActionResult<Facility>> getfacilitybyid(int id)
        {
            return await _context.Facilities.Include(e => e.PG).ThenInclude(e => e.Area).FirstOrDefaultAsync(e => e.FacilityId == id);
        }

        public async Task<ActionResult<Facility>> addfacility(Facility facility)
        {
            await _context.Facilities.AddAsync(facility);
            _context.SaveChangesAsync();
            return facility;
        }

        public async Task<ActionResult<Facility>> updatefacility(int id, Facility facility)
        {
            var res = await _context.Facilities.FirstOrDefaultAsync(e => e.FacilityId == id);
            res.FacilityId = facility.FacilityId;
            res.FacilityName = facility.FacilityName;
            res.Description = facility.Description;
            res.IsAvailable = facility.IsAvailable;
            res.ExtraCost= facility.ExtraCost;
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<Facility>> deletefacility(int id)
        {
            var res = await _context.Facilities.FirstOrDefaultAsync(e => e.FacilityId == id);
            _context.Remove(res);
            await _context.SaveChangesAsync();
            return res;
        }

        public async Task<IEnumerable<Facility>> SearchFacilityAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await _context.Facilities
                    .Include(e => e.PG)
                    .ThenInclude(e => e.Area)
                    .ToListAsync();
            }

            searchTerm = searchTerm.ToLower();

            return await _context.Facilities
                .Include(e => e.PG)
                .ThenInclude(e => e.Area)
                .Where(a =>
                    a.FacilityId.Equals(searchTerm) ||
                    a.Description.ToLower().Contains(searchTerm) ||
                    a.ExtraCost.Equals(searchTerm) ||
                    a.FacilityName.ToString().Contains(searchTerm)
                )
                .ToListAsync();
        }

    }
}
