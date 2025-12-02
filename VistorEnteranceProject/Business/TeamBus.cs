using Entity;
using Repository;

namespace Business
{
    public class TeamBus : ITeamBus
    {
        private readonly ITeamRepository _repository;
        public TeamBus(ITeamRepository teamRepository)
        {
            _repository = teamRepository;
        }
        public async Task<IEnumerable<TeamEntity>> GetAllTeams()
        {
            try
            {
                return await _repository.GetAllTeams();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<TeamEntity?> GetTeamByCode(string code)
        {
            try
            {
                return await _repository.GetTeamByCode(code);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<TeamEntity?> GetTeamById(int id)
        {
            try
            {
                return await _repository.GetTeamById(id);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
