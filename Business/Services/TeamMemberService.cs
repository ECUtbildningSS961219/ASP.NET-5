using Data.Entities;
using Data.Repositories;
using Domain.CommonModels;
using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Business.Services
{
    public interface ITeamMemberService
    {
        Task<RepositoryResult<IEnumerable<TeamMemberEntity>>> GetAllAsync();
        Task<RepositoryResult<TeamMemberEntity>> GetByIdAsync(int id);
        Task<RepositoryResult<TeamMemberEntity>> UpdateMemberAsync(int id, AddMemberFormModel model, IFormFile? imageFile = null, string? webRootPath = null);
        Task<RepositoryResult<TeamMemberEntity>> DeleteMemberAsync(int id);
        Task<RepositoryResult<TeamMemberEntity>> AddMemberAsync(AddMemberFormModel model, IFormFile? imageFile, string wwwRootPath);

    }

    public class TeamMemberService : ITeamMemberService
    {
        private readonly ITeamMemberRepository _repository;

        public TeamMemberService(ITeamMemberRepository repository)
        {
            _repository = repository;
        }

        public async Task<RepositoryResult<TeamMemberEntity>> AddMemberAsync(AddMemberFormModel model, IFormFile? imageFile, string webRootPath)
        {
            string? fileName = null;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadDir = Path.Combine(webRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);

                fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadDir, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);
            }

            model.SetDateOfBirth();

            var entity = new TeamMemberEntity
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                JobTitle = model.JobTitle,
                DateOfBirth = model.DateOfBirth ?? DateTime.MinValue,
                ProfileImage = fileName,
                Address = new TeamMemberAddressEntity
                {
                    StreetName = model.Address?.StreetName ?? "",
                    PostalCode = model.Address?.PostalCode ?? "",
                    City = model.Address?.City ?? ""
                }
            };

            var addResult = await _repository.AddAsync(entity);
            return addResult.Succeeded
                ? RepositoryResult<TeamMemberEntity>.Success(entity)
                : RepositoryResult<TeamMemberEntity>.Fail(addResult.StatusCode, addResult.Error ?? "Unknown error");
        }



        public async Task<RepositoryResult<IEnumerable<TeamMemberEntity>>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<RepositoryResult<TeamMemberEntity>> GetByIdAsync(int id)
            => await _repository.GetAsync(x => x.Id == id, x => x.Address);

        public async Task<RepositoryResult<TeamMemberEntity>> UpdateMemberAsync(int id, AddMemberFormModel model, IFormFile? imageFile = null, string? webRootPath = null)
        {
            var existing = await _repository.GetAsync(x => x.Id == id, x => x.Address);
            if (!existing.Succeeded || existing.Result == null)
                return RepositoryResult<TeamMemberEntity>.Fail(404, "Member not found");

            model.SetDateOfBirth();

            var entity = existing.Result;
            entity.FirstName = model.FirstName;
            entity.LastName = model.LastName;
            entity.Email = model.Email;
            entity.Phone = model.Phone;
            entity.JobTitle = model.JobTitle;
            entity.DateOfBirth = model.DateOfBirth ?? entity.DateOfBirth;

            if (model.Address != null)
            {
                entity.Address.StreetName = model.Address.StreetName ?? "";
                entity.Address.PostalCode = model.Address.PostalCode ?? "";
                entity.Address.City = model.Address.City ?? "";
            }

            if (imageFile != null && imageFile.Length > 0 && !string.IsNullOrEmpty(webRootPath))
            {
                var uploadDir = Path.Combine(webRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);

                if (!string.IsNullOrEmpty(entity.ProfileImage))
                {
                    var oldFilePath = Path.Combine(uploadDir, entity.ProfileImage);
                    if (File.Exists(oldFilePath))
                        File.Delete(oldFilePath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadDir, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);

                entity.ProfileImage = fileName;
            }

            var update = await _repository.UpdateAsync(entity);
            return update.Succeeded
                ? RepositoryResult<TeamMemberEntity>.Success(entity)
                : RepositoryResult<TeamMemberEntity>.Fail(update.StatusCode, update.Error ?? "Unknown error");
        }

        public async Task<RepositoryResult<TeamMemberEntity>> DeleteMemberAsync(int id)
        {
            var result = await _repository.GetAsync(x => x.Id == id);
            if (!result.Succeeded || result.Result == null)
                return RepositoryResult<TeamMemberEntity>.Fail(404, "Member not found");

            var deleteResult = await _repository.DeleteAsync(result.Result);
            return deleteResult.Succeeded
                ? RepositoryResult<TeamMemberEntity>.Success(result.Result)
                : RepositoryResult<TeamMemberEntity>.Fail(deleteResult.StatusCode, deleteResult.Error ?? "Unknown error");
        }
    }
}
