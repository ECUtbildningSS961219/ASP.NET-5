using Data.Contexts;
using Data.Entities;

namespace Data.Repositories
{
    public interface IStatusRepository : IBaseRepository<StatusEntity>
    {
    }

    public class StatusRepository : BaseRepository<StatusEntity>, IStatusRepository
    {
        public StatusRepository(DataContext context) : base(context)
        {
        }
    }
}
