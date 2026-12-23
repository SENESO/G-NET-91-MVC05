using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public class MemberService : IMemberService
    {
        private const string PhotoFolder = "members";

        private readonly IMemberRepository _memberRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IAttachmentService attachmentService, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            return _mapper.Map<IEnumerable<MemberViewModel>>(_memberRepository.GetAll());
        }

        public MemberDetailsViewModel? GetMemberDetails(int id)
        {
            var member = _memberRepository.GetById(id);
            return member == null ? null : _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<MemberResult> CreateMember(CreateMemberViewModel model)
        {
            if (_memberRepository.EmailExists(model.Email))
                return MemberResult.EmailExists;
            if (_memberRepository.PhoneExists(model.Phone))
                return MemberResult.PhoneExists;

            var member = _mapper.Map<Member>(model);
            member.JoinDate = DateTime.Now;
            member.CreatedAt = DateTime.Now;

            if (model.PhotoFile is { Length: > 0 })
            {
                member.Photo = await _attachmentService.UploadAsync(
                    model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, PhotoFolder);
                if (member.Photo == null)
                    return MemberResult.InvalidPhoto;
            }

            try
            {
                _memberRepository.Add(member);
                _memberRepository.SaveChanges();
            }
            catch
            {
                if (member.Photo != null)
                    _attachmentService.Delete(member.Photo, PhotoFolder);
                throw;
            }
            return MemberResult.Success;
        }

        public UpdateMemberViewModel? GetMemberForUpdate(int id)
        {
            var member = _memberRepository.GetById(id);
            return member == null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<MemberResult> UpdateMember(int id, UpdateMemberViewModel model)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                return MemberResult.NotFound;
            if (_memberRepository.EmailExists(model.Email, id))
                return MemberResult.EmailExists;
            if (_memberRepository.PhoneExists(model.Phone, id))
                return MemberResult.PhoneExists;

            string? newPhoto = null;
            if (model.PhotoFile is { Length: > 0 })
            {
                newPhoto = await _attachmentService.UploadAsync(
                    model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, PhotoFolder);
                if (newPhoto == null)
                    return MemberResult.InvalidPhoto;
            }

            // map onto the existing member, so name and join date stay as they are
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            var oldPhoto = member.Photo;
            if (newPhoto != null)
                member.Photo = newPhoto;

            try
            {
                _memberRepository.Update(member);
                _memberRepository.SaveChanges();
            }
            catch
            {
                if (newPhoto != null)
                    _attachmentService.Delete(newPhoto, PhotoFolder);
                throw;
            }

            if (newPhoto != null && oldPhoto != null)
                _attachmentService.Delete(oldPhoto, PhotoFolder);

            return MemberResult.Success;
        }

        public MemberResult DeleteMember(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                return MemberResult.NotFound;
            if (_memberRepository.HasActiveMembership(id))
                return MemberResult.HasActiveMembership;

            var photo = member.Photo;
            _memberRepository.Delete(member);
            _memberRepository.SaveChanges();

            if (photo != null)
                _attachmentService.Delete(photo, PhotoFolder);

            return MemberResult.Success;
        }

        public string? GetMemberPhoto(int id)
        {
            return _memberRepository.GetById(id)?.Photo;
        }
    }
}
