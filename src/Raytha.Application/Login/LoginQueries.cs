using Microsoft.EntityFrameworkCore;
using Raytha.Application.Common.Interfaces;

namespace Raytha.Application.Login;

public static class LoginQueries
{
    /// <summary>The account as the cookie session sees it: roles, permissions, and groups.</summary>
    public static LoginDto? FindLogin(this IRaythaDbContext db, Guid userId)
    {
        var dto = db.Users
            .Include(u => u.Roles)
            .ThenInclude(r => r.ContentTypeRolePermissions)
            .ThenInclude(p => p.ContentType)
            .Where(u => u.Id == userId)
            .Select(LoginDto.GetProjectionExpression())
            .FirstOrDefault();

        return dto;
    }
}
