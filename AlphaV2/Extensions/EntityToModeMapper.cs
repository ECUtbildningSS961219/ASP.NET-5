using Data.Entities;
using Domain.Models;

namespace AlphaV2.Extensions
{
    public static class EntityToModelMapper
    {
        public static Member ToMember(this MemberEntity entity)
        {
            return new Member
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Email = entity.Email,
                Phone = entity.PhoneNumber,
                JobTitle = entity.JobTitle,
                Address = entity.Address == null ? null : new MemberAddress
                {
                    StreetName = entity.Address.StreetName,
                    PostalCode = entity.Address.PostalCode,
                    City = entity.Address.City
                }
            };
        }
    }
}
