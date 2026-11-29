using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly Dictionary<string, Member> _members = new(StringComparer.OrdinalIgnoreCase);

    public void Save(Member member) => _members[member.ID] = member;
    public Member? FindById(string memberID) => _members.GetValueOrDefault(memberID);
    public IReadOnlyList<Member> FindAll() => [.. _members.Values];
}
