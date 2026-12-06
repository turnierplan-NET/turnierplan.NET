using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;

namespace Turnierplan.Server.Infrastructure.Database.Extensions;

internal static class DbSetExtensions
{
    /// <remarks>
    /// There are places which do not call this method since they need to, for example, include navigation properties in the query.
    /// </remarks>
    public static async Task<T?> FindByPublicIdAsync<T>(this DbSet<T> set, PublicId id, CancellationToken cancellationToken = default)
        where T : EntityBase<long>, IEntityWithPublicId
    {
        return await set.Where(x => x.PublicId == id).FirstOrDefaultAsync(cancellationToken);
    }
}
