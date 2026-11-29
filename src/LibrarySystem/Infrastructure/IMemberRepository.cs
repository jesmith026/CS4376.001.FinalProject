using LibrarySystem.Domain;

namespace LibrarySystem.Infrastructure;

public interface IMemberRepository
{
    void Save(Member member);
    Member? FindById(string memberID);
    IReadOnlyList<Member> FindAll();
}
