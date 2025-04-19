using Data.Repositories;
using Microsoft.AspNetCore.Identity;
using Data.Entities;
using Domain.Models;
using Microsoft.Extensions.Logging;
using Domain.CommonModels;

namespace Business.Services
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberEntity>> GetAllMembers();
        Task<MemberEntity> GetMemberByIdAsync(int id);
        Task AddMemberAsync(AddMemberFormModel model);
        Task UpdateMemberAsync(int id, AddMemberFormModel model);
        Task DeleteMemberAsync(int id);
        Task<ServiceResult<Member>> GetMemberByEmailAsync(string email);
        Task<ServiceResult<bool>> GoogleSignInAsync(string email);
        Task<ServiceResult<bool>> RegisterAsync(MemberSignUpForm model);
    }

    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _repository;
        private readonly UserManager<MemberEntity> _userManager;
        private readonly SignInManager<MemberEntity> _signInManager;
        private readonly ILogger<MemberService> _logger;

        public MemberService(
            IMemberRepository repository, 
            UserManager<MemberEntity> userManager,
            SignInManager<MemberEntity> signInManager,
            ILogger<MemberService> logger)
        {
            _repository = repository;
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        public async Task<IEnumerable<MemberEntity>> GetAllMembers()
        {
            var result = await _repository.GetAllAsync();

            if (!result.Succeeded)
                throw new Exception($"Error fetching members: {result.Error}");

            return result.Result ?? new List<MemberEntity>();
        }

        public async Task<MemberEntity> GetMemberByIdAsync(int id)
        {
            var result = await _repository.GetAsync(m => m.Id == id.ToString());


            if (!result.Succeeded || result.Result == null)
                throw new Exception("Member not found.");

            return result.Result;
        }

        public async Task AddMemberAsync(AddMemberFormModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            var address = new MemberAddressEntity
            {
                StreetName = model.Address?.StreetName ?? "",
                PostalCode = model.Address?.PostalCode ?? "",
                City = model.Address?.City ?? ""
            };

            var memberEntity = new MemberEntity
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.Phone,
                JobTitle = model.JobTitle,
                Address = address,
                DateOfBirth = model.DateOfBirth ?? DateTime.MinValue
            };

            var result = await _userManager.CreateAsync(memberEntity, "DefaultPassword123!");

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to create member: {errors}");
            }
        }

        public async Task UpdateMemberAsync(int id, AddMemberFormModel model)
        {
            var result = await _repository.GetAsync(x => x.Id == id.ToString());

            if (!result.Succeeded || result.Result == null)
                throw new Exception("Member not found.");

            var memberEntity = result.Result;

            memberEntity.FirstName = model.FirstName;
            memberEntity.LastName = model.LastName;
            memberEntity.Email = model.Email;
            memberEntity.PhoneNumber = model.Phone;
            memberEntity.JobTitle = model.JobTitle;

            if (model.Address == null
                || string.IsNullOrWhiteSpace(model.Address.StreetName)
                || string.IsNullOrWhiteSpace(model.Address.PostalCode)
                || string.IsNullOrWhiteSpace(model.Address.City))
            {
                throw new ArgumentException("All address fields are required.");
            }

            if (memberEntity.Address == null)
                memberEntity.Address = new MemberAddressEntity();

            memberEntity.Address.StreetName = model.Address.StreetName;
            memberEntity.Address.PostalCode = model.Address.PostalCode;
            memberEntity.Address.City = model.Address.City;

            if (!model.DateOfBirth.HasValue)
                throw new ArgumentException("Date of Birth is required.");

            memberEntity.DateOfBirth = model.DateOfBirth.Value;

            var updateResult = await _userManager.UpdateAsync(memberEntity);

            if (!updateResult.Succeeded)
                throw new Exception($"Error updating member: {string.Join(", ", updateResult.Errors.Select(e => e.Description))}");
        }

        public async Task DeleteMemberAsync(int id)
        {
            var memberResult = await _repository.GetAsync(x => x.Id == id.ToString());

            if (!memberResult.Succeeded || memberResult.Result == null)
                throw new Exception("Member not found.");

            var deleteResult = await _userManager.DeleteAsync(memberResult.Result);

            if (!deleteResult.Succeeded)
                throw new Exception($"Error deleting member: {string.Join(", ", deleteResult.Errors.Select(e => e.Description))}");
        }

        public async Task<ServiceResult<Member>> GetMemberByEmailAsync(string email)
        {
            try
            {
                var memberEntity = await _userManager.FindByEmailAsync(email);
                if (memberEntity == null)
                {
                    return new ServiceResult<Member>
                    {
                        Succeeded = false,
                        Error = "Member not found"
                    };
                }

                var member = new Member
                {
                    Id = memberEntity.Id,
                    FirstName = memberEntity.FirstName,
                    LastName = memberEntity.LastName,
                    Email = memberEntity.Email
                };

                return new ServiceResult<Member>
                {
                    Succeeded = true,
                    Result = member
                };
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error getting member by email: {ex.Message}");
                return new ServiceResult<Member>
                {
                    Succeeded = false,
                    Error = "Failed to get member by email"
                };
            }
        }

        public async Task<ServiceResult<bool>> GoogleSignInAsync(string email)
        {
            try
            {
                var memberEntity = await _userManager.FindByEmailAsync(email);
                if (memberEntity == null)
                {
                    return new ServiceResult<bool>
                    {
                        Succeeded = false,
                        Error = "Member not found"
                    };
                }

                await _signInManager.SignInAsync(memberEntity, isPersistent: true);

                return new ServiceResult<bool>
                {
                    Succeeded = true,
                    Result = true
                };
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error signing in with Google: {ex.Message}");
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Error = "Failed to sign in with Google"
                };
            }
        }

        public async Task<ServiceResult<bool>> RegisterAsync(MemberSignUpForm model)
        {
            try
            {
                var memberEntity = new MemberEntity
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    UserName = model.Email
                };

                var result = await _userManager.CreateAsync(memberEntity, model.Password);

                if (!result.Succeeded)
                {
                    return new ServiceResult<bool>
                    {
                        Succeeded = false,
                        Error = string.Join(", ", result.Errors.Select(e => e.Description))
                    };
                }

                return new ServiceResult<bool>
                {
                    Succeeded = true,
                    Result = true
                };
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error registering user: {ex.Message}");
                return new ServiceResult<bool>
                {
                    Succeeded = false,
                    Error = "Failed to register user"
                };
            }
        }
    }
}
