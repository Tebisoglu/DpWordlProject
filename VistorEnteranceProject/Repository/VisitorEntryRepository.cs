using Entity;
using Microsoft.EntityFrameworkCore;
namespace Repository
{
    public class VisitorEntryRepository : IVisitorEntryRepository
    {
        private readonly VisitorEntryDBContext _context;
        public VisitorEntryRepository(VisitorEntryDBContext context)
        {
                _context = context;
        }
        public async Task AddVisitorEntryAsync(VisitorEntryEntity entry)
        {
            _context.VisitorEntryEntities.Add(entry);
            
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EntryExistsByEntranceIdAsync(string entranceId)
        {
           return await _context.VisitorEntryEntities.AnyAsync(i=> i.EntranceId  == entranceId);
        }

        public async Task<IEnumerable<VisitorEntryEntity>> GetAllEntriesAsync()
        {
            return await _context.VisitorEntryEntities.AsNoTracking().ToListAsync();
        }

        public async Task<VisitorEntryEntity?> GetEntryByIdAsync(Guid id)
        {
            return await _context.VisitorEntryEntities.FindAsync(id);
        }
    }
}
