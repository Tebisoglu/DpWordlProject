using Dto;
using Entity;
using IBusiness;
using Repository;

namespace Business
{
    public class VisitorEntryBus : IVisitorEntryBus
    {
        private readonly IVisitorEntryRepository _visitorEntryRepository;
        private readonly ITeamRepository _teamRepository;
        public VisitorEntryBus(IVisitorEntryRepository visitorEntryRepository, ITeamRepository teamRepository)
        {
            _visitorEntryRepository = visitorEntryRepository;
            _teamRepository = teamRepository;
        }

        public async Task<VisitorEntryAddViewDto> CheckInVisitorAsync(VisitorEntryAddDto request)
        {
            if (!await IsEntranceIdValidAsync(request.EntranceId))
            {
                throw new ArgumentException("Please enter valid ID.");
            }
            if (!request.AcceptedRules)
            {
                throw new ArgumentException("Please accept policy and rules.");
            }

            var team = await _teamRepository.GetTeamByCode(request.TeamCode);
            if (team == null)
            {
                throw new ArgumentException("Please select valid Team.");
            }

            // (Mapping: DTO -> Entity)
            var addVisitorEntryModel = Mapper.MapVisitoryAddDtoToAddEntity(request);
            await _visitorEntryRepository.AddVisitorEntryAsync(addVisitorEntryModel);
            var viewModel = Mapper.MapVisitorEntryEntityToViewDto(addVisitorEntryModel);

            return viewModel;

        }

        public async Task<bool> EntryExistsByEntranceIdAsync(string entranceId)
        {
            try
            {
                return await _visitorEntryRepository.EntryExistsByEntranceIdAsync(entranceId);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<IEnumerable<VisitorEntryEntity>> GetAllEntriesAsync()
        {
            try
            {
                return await _visitorEntryRepository.GetAllEntriesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<VisitorEntryEntity?> GetEntryByIdAsync(Guid id)
        {
            try
            {
                return await _visitorEntryRepository.GetEntryByIdAsync(id);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Task<bool> IsEntranceIdValidAsync(string entranceId)
        {
            return Task.FromResult(!string.IsNullOrWhiteSpace(entranceId));
        }
    }
}
