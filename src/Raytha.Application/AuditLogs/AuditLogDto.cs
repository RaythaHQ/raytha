using System.Linq.Expressions;
using AlephMapper;
using CSharpVitamins;
using Raytha.Application.Common.Models;
using Raytha.Domain.Entities;

namespace Raytha.Application.AuditLogs;

public partial record AuditLogDto : BaseAuditableEntityDto
{
    public string Category { get; init; } = null!;
    public string Request { get; init; } = null!;
    public string UserEmail { get; init; } = null!;
    public string? ImpersonatorEmail { get; init; }
    public string IpAddress { get; set; } = null!;

    public ShortGuid? EntityId { get; init; }

    [Projectable]
    public static AuditLogDto GetProjection(AuditLog auditLog) =>
        new()
        {
            Id = auditLog.Id,
            CreationTime = auditLog.CreationTime,
            Category = auditLog.Category,
            UserEmail = auditLog.UserEmail,
            ImpersonatorEmail = auditLog.ImpersonatorEmail,
            Request = auditLog.Request,
            IpAddress = auditLog.IpAddress,
            EntityId = auditLog.EntityId,
        };
}
