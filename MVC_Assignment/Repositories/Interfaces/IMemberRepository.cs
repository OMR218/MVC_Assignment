using MVC_Assignment.Entities;
using System.Linq.Expressions;

namespace MVC_Assignment.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddMemberAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
    }
}
