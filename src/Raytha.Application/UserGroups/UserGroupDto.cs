using System.Linq.Expressions;
using AlephMapper;
using Raytha.Application.Common.Models;
using Raytha.Domain.Entities;

namespace Raytha.Application.UserGroups;

public partial record UserGroupDto : BaseAuditableEntityDto
{
    public string Label { get; init; } = string.Empty;
    public string DeveloperName { get; init; } = string.Empty;

    [Projectable]
    public static UserGroupDto? GetProjection(UserGroup? entity) =>
        entity == null
            ? null
            : new UserGroupDto
            {
                Id = entity.Id,
                Label = entity.Label,
                DeveloperName = entity.DeveloperName,
                CreatorUserId = entity.CreatorUserId,
                CreationTime = entity.CreationTime,
                LastModificationTime = entity.LastModificationTime,
                LastModifierUserId = entity.LastModifierUserId
            };
}
