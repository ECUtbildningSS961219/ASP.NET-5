using Data.Contexts;
using Data.Entities;
using Domain.CommonModels;
using Microsoft.AspNetCore.Identity;

namespace Data.Repositories
{
    public interface IRoleRepository : IBaseRepository<IdentityRole>
    {
    }

    public class RoleRepository : BaseRepository<IdentityRole>, IRoleRepository
    {
        public RoleRepository(DataContext context) : base(context)
        {
        }
    }
} 