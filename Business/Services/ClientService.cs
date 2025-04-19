using Data.Entities;
using Data.Repositories;
using Domain.CommonModels;
using Domain.Models;

namespace Business.Services
{
    public interface IClientService
    {
        Task<ServiceResult<Client>> CreateClientAsync(Client client);
        Task<ServiceResult<Client>> GetClientAsync(string id);
        Task<ServiceResult<IEnumerable<Client>>> GetClientsAsync();
        Task<ServiceResult<Client>> UpdateClientAsync(Client client);
        Task<ServiceResult> DeleteClientAsync(string id);
        Task<ServiceResult<Client>> GetClientByNameAsync(string name);
    }

    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<ServiceResult<Client>> CreateClientAsync(Client client)
        {
            var entity = new ClientEntity
            {
                Id = Guid.NewGuid().ToString(),
                Name = client.Name,
                Description = client.Description,
                CreatedAt = client.CreatedAt,
                UpdatedAt = client.UpdatedAt
            };

            var result = await _clientRepository.AddAsync(entity);
            if (!result.Succeeded)
            {
                return ServiceResult<Client>.Failure(result.Error ?? "Failed to create client", result.StatusCode);
            }

            return ServiceResult<Client>.Success(MapToModel(entity));
        }

        public async Task<ServiceResult<Client>> GetClientAsync(string id)
        {
            var result = await _clientRepository.GetAsync(c => c.Id == id);

            if (!result.Succeeded || result.Result == null)
            {
                return ServiceResult<Client>.Failure("Client not found", 404);
            }

            return ServiceResult<Client>.Success(MapToModel(result.Result));
        }

        public async Task<ServiceResult<IEnumerable<Client>>> GetClientsAsync()
        {
            var result = await _clientRepository.GetAllAsync();

            if (!result.Succeeded)
            {
                return ServiceResult<IEnumerable<Client>>.Failure(result.Error ?? "Failed to get clients", result.StatusCode);
            }

            var clients = result.Result?.Select(MapToModel) ?? Enumerable.Empty<Client>();

            return ServiceResult<IEnumerable<Client>>.Success(clients);
        }

        public async Task<ServiceResult<Client>> UpdateClientAsync(Client client)
        {
            var entity = await _clientRepository.GetAsync(c => c.Id == client.Id);

            if (!entity.Succeeded || entity.Result == null)
            {
                return ServiceResult<Client>.Failure("Client not found", 404);
            }

            entity.Result.Name = client.Name;
            entity.Result.Description = client.Description;
            entity.Result.UpdatedAt = DateTime.UtcNow;

            var result = await _clientRepository.UpdateAsync(entity.Result);

            if (!result.Succeeded)
            {
                return ServiceResult<Client>.Failure(result.Error ?? "Failed to update client", result.StatusCode);
            }

            return ServiceResult<Client>.Success(MapToModel(entity.Result));
        }

        public async Task<ServiceResult> DeleteClientAsync(string id)
        {
            var result = await _clientRepository.DeleteByIdAsync(id);

            if (!result.Succeeded)
            {
                return ServiceResult.Failure(result.Error ?? "Failed to delete client", result.StatusCode);
            }

            return ServiceResult.Success(204);
        }

        public async Task<ServiceResult<Client>> GetClientByNameAsync(string name)
        {
            var result = await _clientRepository.GetAsync(c => c.Name == name);

            if (!result.Succeeded || result.Result == null)
            {
                return ServiceResult<Client>.Failure("Client not found", 404);
            }

            return ServiceResult<Client>.Success(MapToModel(result.Result));
        }

        private static Client MapToModel(ClientEntity entity)
        {
            return new Client
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
} 