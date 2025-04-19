using Business.Services;
using Data.Entities;
using Data.Repositories;
using Domain.CommonModels;
using Domain.Models;
using System.Linq.Expressions;

namespace Business.Services;
public interface IProjectService
{
    Task<ProjectResult> CreateProjectAsync(AddProjectFormData formData);
    Task<ProjectResult<Project>> GetProjectAsync(string id);
    Task<ProjectResult<IEnumerable<Project>>> GetProjectsAsync();

    Task<ProjectResult> UpdateProjectAsync(AddProjectFormData formData);
    Task<ProjectResult> DeleteProjectAsync(string id);
    Task<ProjectResult> AddProjectMemberAsync(string projectId, string memberId);
}


public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IStatusService _statusService;

    public ProjectService(IProjectRepository projectRepository, IStatusService statusService)
    {
        _projectRepository = projectRepository;
        _statusService = statusService;
    }

    public async Task<ProjectResult> CreateProjectAsync(AddProjectFormData formData)
    {
        try
        {
            if (formData == null)
                return new ProjectResult { Succeeded = false, StatusCode = 400, Error = "Form data cannot be null." };

            var status = await _statusService.GetStatusByIdAsync(1);
            if (!status.Succeeded)
                return new ProjectResult { Succeeded = false, StatusCode = status.StatusCode, Error = status.Error };

            var teamMembers = new List<TeamMemberEntity>();
            if (formData.TeamMemberIds != null && formData.TeamMemberIds.Any())
            {
                var membersResult = await _projectRepository.GetTeamMembersByIdsAsync(formData.TeamMemberIds);
                if (membersResult.Succeeded && membersResult.Result != null)
                {
                    teamMembers.AddRange(membersResult.Result);
                }
            }

            var projectEntity = new ProjectEntity
            {
                ProjectName = formData.ProjectName,
                Description = formData.Description,
                StartDate = formData.StartDate,
                EndDate = formData.EndDate,
                Budget = formData.Budget,
                StatusId = status.Result?.Id ?? 0,
                ClientId = formData.ClientId,
                Image = formData.Image,
                Members = teamMembers
            };

            var result = await _projectRepository.AddAsync(projectEntity);
            if (!result.Succeeded)
                return new ProjectResult { Succeeded = false, StatusCode = result.StatusCode, Error = result.Error };

            return new ProjectResult { Succeeded = true, StatusCode = 201, Result = projectEntity };
        }
        catch (Exception ex)
        {
            return new ProjectResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
        }
    }


    public async Task<ProjectResult<IEnumerable<Project>>> GetProjectsAsync()
    {
        var includes = new Expression<Func<ProjectEntity, object>>[]
        {
            x => x.Status,
            x => x.Members,
            x => x.Client
        };

        var result = await _projectRepository.GetAllAsync(
            sortBy: s => s.Created,
            orderByDescending: true,
            includes: includes
        );

        if (!result.Succeeded || result.Result == null)
        {
            return new ProjectResult<IEnumerable<Project>>
            {
                Succeeded = false,
                StatusCode = result.StatusCode,
                Error = result.Error
            };
        }

        var projects = result.Result.Select(p => new Project
        {
            Id = p.Id,
            ProjectName = p.ProjectName,
            Description = p.Description,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            CreatedAt = p.Created,
            Status = new Status
            {
                Id = p.Status.Id,
                StatusName = p.Status.StatusName
            },
            Client = p.Client != null ? new Client
            {
                Id = p.Client.Id,
                Name = p.Client.Name,
                Description = p.Client.Description,
                CreatedAt = p.Client.CreatedAt,
                UpdatedAt = p.Client.UpdatedAt
            } : null,
            Budget = p.Budget,
            Image = p.Image,
            Members = p.Members.Select(m => new Member
            {
                Id = m.Id.ToString(),
                FirstName = m.FirstName,
                LastName = m.LastName,
                Email = m.Email,
                Phone = m.Phone,
                JobTitle = m.JobTitle,
                ProfileImage = m.ProfileImage
            }).ToList()
        });

        return new ProjectResult<IEnumerable<Project>>
        {
            Succeeded = true,
            StatusCode = 200,
            Result = projects
        };
    }

    public async Task<ProjectResult<Project>> GetProjectAsync(string id)
    {
        var includes = new Expression<Func<ProjectEntity, object>>[]
        {
            x => x.Status,
            x => x.Members,
            x => x.Client
        };

        var response = await _projectRepository.GetAsync(
            x => x.Id == id,
            includes
        );

        if (!response.Succeeded || response.Result == null)
        {
            return new ProjectResult<Project>
            {
                Succeeded = false,
                StatusCode = 404,
                Error = $"Project '{id}' was not found."
            };
        }

        var p = response.Result;

        var model = new Project
        {
            Id = p.Id,
            ProjectName = p.ProjectName,
            Description = p.Description,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            CreatedAt = p.Created,
            Budget = p.Budget,
            Status = new Status
            {
                Id = p.Status.Id,
                StatusName = p.Status.StatusName
            },
            Image = p.Image,
            Client = p.Client != null ? new Client
            {
                Id = p.Client.Id,
                Name = p.Client.Name,
                Description = p.Client.Description,
                CreatedAt = p.Client.CreatedAt,
                UpdatedAt = p.Client.UpdatedAt
            } : null,
            Members = p.Members.Select(m => new Member
            {
                Id = m.Id.ToString(),
                FirstName = m.FirstName,
                LastName = m.LastName,
                Email = m.Email,
                Phone = m.Phone,
                JobTitle = m.JobTitle,
                ProfileImage = m.ProfileImage
            }).ToList()
        };

        return new ProjectResult<Project>
        {
            Succeeded = true,
            StatusCode = 200,
            Result = model
        };
    }
    public async Task<ProjectResult> UpdateProjectAsync(AddProjectFormData formData)
    {
        if (formData == null || string.IsNullOrWhiteSpace(formData.Id))
        {
            return new ProjectResult
            {
                Succeeded = false,
                StatusCode = 400,
                Error = "Missing or invalid project ID."
            };
        }

        var existingResult = await _projectRepository.GetAsync(
            x => x.Id == formData.Id,
            x => x.Members
        );
        
        if (!existingResult.Succeeded || existingResult.Result == null)
        {
            return new ProjectResult
            {
                Succeeded = false,
                StatusCode = 404,
                Error = "Project not found."
            };
        }

        var entity = existingResult.Result;

        entity.ProjectName = formData.ProjectName;
        entity.Description = formData.Description;
        entity.StartDate = formData.StartDate;
        entity.EndDate = formData.EndDate;
        entity.StatusId = formData.StatusId;
        entity.ClientId = formData.ClientId;
        entity.Image = formData.Image;
        
        if (formData.TeamMemberIds != null)
        {
            entity.Members.Clear();
            
            if (formData.TeamMemberIds.Any())
            {
                var membersResult = await _projectRepository.GetTeamMembersByIdsAsync(formData.TeamMemberIds);
                if (membersResult.Succeeded && membersResult.Result != null)
                {
                    foreach (var member in membersResult.Result)
                    {
                        entity.Members.Add(member);
                    }
                }
            }
        }

        var updateResult = await _projectRepository.UpdateAsync(entity);

        return updateResult.Succeeded
            ? new ProjectResult { Succeeded = true, StatusCode = 200 }
            : new ProjectResult { Succeeded = false, StatusCode = updateResult.StatusCode, Error = updateResult.Error };
    }
    public async Task<ProjectResult> DeleteProjectAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return new ProjectResult
            {
                Succeeded = false,
                StatusCode = 400,
                Error = "Missing project ID."
            };
        }

        var result = await _projectRepository.DeleteByIdAsync(id);

        return result.Succeeded
            ? new ProjectResult { Succeeded = true, StatusCode = 200 }
            : new ProjectResult { Succeeded = false, StatusCode = result.StatusCode, Error = result.Error };
    }

    public async Task<ProjectResult> AddProjectMemberAsync(string projectId, string memberId)
    {
        var projectResult = await _projectRepository.GetAsync(x => x.Id == projectId);
        if (!projectResult.Succeeded || projectResult.Result == null)
        {
            return new ProjectResult
            {
                Succeeded = false,
                StatusCode = 404,
                Error = "Project not found."
            };
        }

        var teamMember = await _projectRepository.GetTeamMemberByIdAsync(memberId);
        if (teamMember == null)
        {
            return new ProjectResult
            {
                Succeeded = false,
                StatusCode = 404,
                Error = "Team member not found."
            };
        }

        var project = projectResult.Result;
        if (!project.Members.Contains(teamMember))
        {
            project.Members.Add(teamMember);
            var updateResult = await _projectRepository.UpdateAsync(project);
            return updateResult.Succeeded
                ? new ProjectResult { Succeeded = true, StatusCode = 200 }
                : new ProjectResult { Succeeded = false, StatusCode = updateResult.StatusCode, Error = updateResult.Error };
        }

        return new ProjectResult
        {
            Succeeded = false,
            StatusCode = 400,
            Error = "Team member is already assigned to this project."
        };
    }
}
