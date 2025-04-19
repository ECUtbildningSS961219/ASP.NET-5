using Data.Contexts;
using Data.Entities;
using Domain.CommonModels;

namespace Data.Repositories
{
    public interface IMemberRepository : IBaseRepository<MemberEntity>
    {
    }

    public class MemberRepository : BaseRepository<MemberEntity>, IMemberRepository
    {
        public MemberRepository(DataContext context) : base(context)
        {
        }
    }
}
