using Entity;

namespace Repository
{
    public interface ITeamRepository
    {
        public Task<IEnumerable<TeamEntity>>GetAllTeams();
        public Task<TeamEntity?> GetTeamById(int id);
        public Task<TeamEntity?> GetTeamByCode(string code);
    }
}
