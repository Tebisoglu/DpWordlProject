using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class TeamRepository : ITeamRepository
    {
        public async Task<IEnumerable<TeamEntity>> GetAllTeams()
        {
            List<TeamEntity> teams = new List<TeamEntity> {
                new TeamEntity { Id = 1, Code = "Finance", Description = "Finance Team" },
                new TeamEntity { Id = 2, Code = "Art", Description = "Art Team" },
                new TeamEntity { Id = 1, Code = "Game", Description = "GameTeam" },
                new TeamEntity { Id = 1, Code = "IT", Description = "IT Team" },
                new TeamEntity { Id = 1, Code = "Support", Description = "Support Team" }
            };

            return teams.OrderBy(i => i.Description);
        }

        public async Task<TeamEntity?> GetTeamById(int id)
        {
            var teams = await GetAllTeams();

            return teams.FirstOrDefault(i => i.Id == id);   
        }

        public async Task<TeamEntity?> GetTeamByCode(string code)
        {
            var teams = await GetAllTeams();

            return teams.FirstOrDefault(i => i.Code == code);
        }
    }
}
