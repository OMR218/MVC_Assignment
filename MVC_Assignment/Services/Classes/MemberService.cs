using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Interfaces;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Member;

namespace MVC_Assignment.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {

            if(_memberRepository.AnyAsync(m => m.Email == member.Email, ct).Result)
            {
                return false; // Email already exists
            }
            if(_memberRepository.AnyAsync(m => m.Phone == member.Phone, ct).Result)
            {
                return false; // Phone number already exists
            }

            // Mapping CreateMemberViewModel to Member entity
            var newMember = new Member
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender,
                DateOfBirth = member.DateOfBirth,
                Address = new Address
                {
                    BuildingNumber = member.BuildingNumber,
                    Street = member.Street,
                    City = member.City
                }

            };

            return await _memberRepository.AddMemberAsync(newMember, ct) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);

            var MemberViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return MemberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberByIdAsync(id, ct);

            // Manual Mapping
            if (member == null)
            {
                return null;
            }
            else
            {
                var memberDetailsViewModel = new MemberDetailsViewModel
                {
                    Id = member.Id,
                    Name = member.Name,
                    Email = member.Email,
                    Phone = member.Phone,
                    Gender = member.Gender.ToString(),
                    DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                    Address = member.Address.ToString()
                };

                return memberDetailsViewModel;
            }

        }
    }
}
