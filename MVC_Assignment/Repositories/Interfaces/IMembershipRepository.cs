using System.Linq.Expressions;

namespace MVC_Assignment.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Entities.Membership, bool>> predicate, CancellationToken ct = default);
    }
}
