using Entity;
namespace Business
{
    public interface ITeamBus
    {
        public Task<IEnumerable<TeamEntity>> GetAllTeams();
        public Task<TeamEntity?> GetTeamById(int id);
        public Task<TeamEntity?> GetTeamByCode(string code);
    }
}
