using System.Linq.Expressions;
using AlephMapper;
using Raytha.Domain.Entities;

namespace Raytha.Application.Common.Models;

public partial record AuditableUserDto : BaseEntityDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public string FullName
    {
        get
        {
            if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName))
                return string.Empty;

            return $"{FirstName} {LastName}";
        }
    }

    [Projectable]
    public static AuditableUserDto? GetProjection(User? entity) =>
        entity == null
            ? null
            : new AuditableUserDto
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                EmailAddress = entity.EmailAddress,
            };
}
