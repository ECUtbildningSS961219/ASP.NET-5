using Data.Contexts;
using Data.Entities;
using Domain.CommonModels;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories
{
    public interface IProjectRepository : IBaseRepository<ProjectEntity>
    {
        Task<TeamMemberEntity?> GetTeamMemberByIdAsync(string memberId);
        Task<RepositoryResult<IEnumerable<TeamMemberEntity>>> GetTeamMembersByIdsAsync(IEnumerable<string> memberIds);
    }

    public class ProjectRepository : BaseRepository<ProjectEntity>, IProjectRepository
    {
        public ProjectRepository(DataContext context) : base(context)
        {
        }

        public async Task<TeamMemberEntity?> GetTeamMemberByIdAsync(string memberId)
        {
            if (int.TryParse(memberId, out int id))
            {
                return await _context.TeamMembers.FindAsync(id);
            }
            return null;
        }

        public async Task<RepositoryResult<IEnumerable<TeamMemberEntity>>> GetTeamMembersByIdsAsync(IEnumerable<string> memberIds)
        {
            try
            {
                var validIds = memberIds.Where(id => int.TryParse(id, out _))
                                      .Select(id => int.Parse(id));

                var members = await _context.TeamMembers
                    .Where(m => validIds.Contains(m.Id))
                    .ToListAsync();

                return new RepositoryResult<IEnumerable<TeamMemberEntity>>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = members
                };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<IEnumerable<TeamMemberEntity>>
                {
                    Succeeded = false,
                    StatusCode = 500,
                    Error = ex.Message
                };
            }
        }
    }
}
