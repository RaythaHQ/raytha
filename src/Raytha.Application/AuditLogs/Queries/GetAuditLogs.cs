using CSharpVitamins;
using FluentValidation;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Raytha.Application.Common.Interfaces;
using Raytha.Application.Common.Models;
using Raytha.Application.Common.Utils;
using Raytha.Domain.ValueObjects;

namespace Raytha.Application.AuditLogs.Queries;

public class GetAuditLogs
{
    public record Query
        : GetPagedEntitiesInputDto,
            IRequest<IQueryResponseDto<ListResultDto<AuditLogDto>>>
    {
        public DateTime? StartDateAsUtc { get; init; }
        public DateTime? EndDateAsUtc { get; init; }
        public string Category { get; init; } = null!;
        public ShortGuid? EntityId { get; init; }
        public string EmailAddress { get; init; } = null!;
        public override string OrderBy { get; init; } = $"CreationTime {SortOrder.DESCENDING}";
    }

    public class Validator : AbstractValidator<Query>
    {
        public Validator()
        {
            RuleFor(x => x.EmailAddress)
                .EmailAddress()
                .When(p => !string.IsNullOrEmpty(p.EmailAddress));
        }
    }

    public class Handler : IRequestHandler<Query, IQueryResponseDto<ListResultDto<AuditLogDto>>>
    {
        private readonly IRaythaDbContext _db;

        public Handler(IRaythaDbContext db)
        {
            _db = db;
        }

        public async ValueTask<IQueryResponseDto<ListResultDto<AuditLogDto>>> Handle(
            Query request,
            CancellationToken cancellationToken
        )
        {
            var query = _db.AuditLogs.AsNoTracking();

            if (request.StartDateAsUtc.HasValue)
            {
                var start = AsUtcDate(request.StartDateAsUtc.Value);
                query = query.Where(p => p.CreationTime >= start);
            }

            if (request.EndDateAsUtc.HasValue)
            {
                var end = AsUtcDate(request.EndDateAsUtc.Value).AddDays(1).AddMilliseconds(-1);
                query = query.Where(p => p.CreationTime <= end);
            }

            if (request.EntityId.HasValue && request.EntityId != Guid.Empty)
                query = query.Where(p => p.EntityId == request.EntityId.Value);

            if (!string.IsNullOrEmpty(request.EmailAddress))
            {
                query = query.Where(d => d.UserEmail.ToLower() == request.EmailAddress.ToLower());
            }

            if (!string.IsNullOrEmpty(request.Category))
            {
                query = query.Where(d => d.Category == request.Category);
            }

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .ApplyPaginationInput(request)
                .Select(AuditLogDto.GetProjectionExpression())
                .ToArrayAsync(cancellationToken);

            return new QueryResponseDto<ListResultDto<AuditLogDto>>(
                new ListResultDto<AuditLogDto>(items, total)
            );
        }

        private static DateTime AsUtcDate(DateTime value) =>
            DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
    }
}
