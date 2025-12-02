using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    public interface ITeamBus
    {
        public Task<IEnumerable<TeamEntity>> GetAllTeams();
        public Task<TeamEntity?> GetTeamById(int id);
        public Task<TeamEntity?> GetTeamByCode(string code);
    }
}
