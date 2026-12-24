using System.Linq.Expressions;
using AlephMapper;
using Raytha.Application.Common.Models;
using Raytha.Application.Roles;
using Raytha.Domain.Entities;

namespace Raytha.Application.Admins;

public partial record AdminDto : BaseFullAuditableEntityDto
{
    public bool IsActive { get; init; }
    public DateTime? LastLoggedInTime { get; init; }

    //base profile
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public string FullName
    {
        get { return FirstName + " " + LastName; }
    }
    public bool IsAdmin { get; init; }

    public IEnumerable<RoleDto> Roles { get; init; } = new List<RoleDto>();

    public IEnumerable<RecentlyAccessedView> RecentlyAccessedViews { get; init; }

    [Projectable]
    public static AdminDto GetProjection(User entity) =>
        new()
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            EmailAddress = entity.EmailAddress,
            LastLoggedInTime = entity.LastLoggedInTime,
            IsActive = entity.IsActive,
            CreatorUserId = entity.CreatorUserId,
            CreationTime = entity.CreationTime,
            LastModificationTime = entity.LastModificationTime,
            LastModifierUserId = entity.LastModifierUserId,
            Roles = entity.Roles.Select(role => RoleDto.GetProjection(role)),
            IsAdmin = entity.IsAdmin,
            RecentlyAccessedViews = entity.RecentlyAccessedViews,
        };
}
