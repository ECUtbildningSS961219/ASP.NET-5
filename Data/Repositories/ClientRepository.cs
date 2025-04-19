using Data.Contexts;
using Data.Entities;

namespace Data.Repositories
{
    public interface IClientRepository : IBaseRepository<ClientEntity> { }

    public class ClientRepository : BaseRepository<ClientEntity>, IClientRepository
    {
        public ClientRepository(DataContext context) : base(context) { }
    }
} 