using System.Linq.Expressions;
using AlephMapper;
using Raytha.Application.Common.Models;
using Raytha.Domain.Entities;

namespace Raytha.Application.Admins;

public partial record ApiKeyDto : BaseEntityDto
{
    public Guid? CreatorUserId { get; init; }
    public AuditableUserDto? CreatorUser { get; init; }
    public DateTime? CreationTime { get; init; }

    [Projectable]
    public static ApiKeyDto GetProjection(ApiKey entity) =>
        new()
        {
            Id = entity.Id,
            CreatorUserId = entity.CreatorUserId,
            CreationTime = entity.CreationTime,
            CreatorUser = AuditableUserDto.GetProjection(entity.CreatorUser),
        };
}
