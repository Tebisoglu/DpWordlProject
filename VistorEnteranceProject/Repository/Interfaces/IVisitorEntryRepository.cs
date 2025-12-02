using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public interface IVisitorEntryRepository
    {
        public Task AddVisitorEntryAsync(VisitorEntryEntity entry);

        public Task<VisitorEntryEntity?> GetEntryByIdAsync(Guid id);

        public Task<bool> EntryExistsByEntranceIdAsync(string entranceId);

        // for admin
        public Task<IEnumerable<VisitorEntryEntity>> GetAllEntriesAsync();
    }
}
