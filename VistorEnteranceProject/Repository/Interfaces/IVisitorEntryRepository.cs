using Entity;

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
