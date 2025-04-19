using Domain.CommonModels;
using Data.Repositories;
using Domain.Models;

namespace Business.Services;

public interface IStatusService
{
    Task<StatusResult<Status>> GetStatusByIdAsync(int id);
    Task<StatusResult<Status>> GetStatusByNameAsync(string statusName);
    Task<StatusResult<IEnumerable<Status>>> GetStatusesAsync();
}

public class StatusService : IStatusService
{
    private readonly IStatusRepository _statusRepository;

    public StatusService(IStatusRepository statusRepository)
    {
        _statusRepository = statusRepository;
    }

    public async Task<StatusResult<IEnumerable<Status>>> GetStatusesAsync()
    {
        var result = await _statusRepository.GetAllAsync();

        if (!result.Succeeded || result.Result == null)
        {
            return new StatusResult<IEnumerable<Status>>
            {
                Succeeded = false,
                StatusCode = result.StatusCode,
                Error = result.Error
            };
        }

        var mapped = result.Result.Select(s => new Status
        {
            Id = s.Id,
            StatusName = s.StatusName
        });

        return new StatusResult<IEnumerable<Status>>
        {
            Succeeded = true,
            StatusCode = 200,
            Result = mapped
        };
    }

    public async Task<StatusResult<Status>> GetStatusByNameAsync(string statusName)
    {
        var result = await _statusRepository.GetAsync(x => x.StatusName == statusName);

        if (!result.Succeeded || result.Result == null)
        {
            return new StatusResult<Status>
            {
                Succeeded = false,
                StatusCode = result.StatusCode,
                Error = result.Error
            };
        }

        var status = result.Result;

        return new StatusResult<Status>
        {
            Succeeded = true,
            StatusCode = 200,
            Result = new Status
            {
                Id = status.Id,
                StatusName = status.StatusName
            }
        };
    }

    public async Task<StatusResult<Status>> GetStatusByIdAsync(int id)
    {
        var result = await _statusRepository.GetAsync(x => x.Id == id);

        if (!result.Succeeded || result.Result == null)
        {
            return new StatusResult<Status>
            {
                Succeeded = false,
                StatusCode = result.StatusCode,
                Error = result.Error
            };
        }

        var status = result.Result;

        return new StatusResult<Status>
        {
            Succeeded = true,
            StatusCode = 200,
            Result = new Status
            {
                Id = status.Id,
                StatusName = status.StatusName
            }
        };
    }
}
