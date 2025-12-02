using Dto;
using Entity;

namespace IBusiness
{
    public interface IVisitorEntryBus
    {

        Task<VisitorEntryEntity?> GetEntryByIdAsync(Guid id);

        Task<bool> EntryExistsByEntranceIdAsync(string entranceId);

        // for admin
        Task<IEnumerable<VisitorEntryEntity>> GetAllEntriesAsync();

        Task<bool> IsEntranceIdValidAsync(string entranceId);

        Task<VisitorEntryAddViewDto> CheckInVisitorAsync(VisitorEntryAddDto request);
    }
}
