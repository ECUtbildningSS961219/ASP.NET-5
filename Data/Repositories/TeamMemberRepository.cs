using Data.Contexts;
using Data.Entities;

namespace Data.Repositories
{
    public interface ITeamMemberRepository : IBaseRepository<TeamMemberEntity>
    {
    }

    public class TeamMemberRepository : BaseRepository<TeamMemberEntity>, ITeamMemberRepository
    {
        public TeamMemberRepository(DataContext context) : base(context)
        {
        }
    }
}
