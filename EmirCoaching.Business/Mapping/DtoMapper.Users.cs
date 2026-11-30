using EmirCoaching.Business.Common;
using EmirCoaching.Business.Dtos;
using EmirCoaching.Entities.Identity;

namespace EmirCoaching.Business.Mapping;

public sealed partial class DtoMapper
{
    // Roller UserManager'dan gelir
    public CurrentUserResponse ToCurrentUserResponse(AppUser user, IReadOnlyList<string> roles) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        FullName = user.FullName,
        Title = user.Title,
        Bio = user.Bio,
        AvatarUrl = Url(user.AvatarPath),
        IsCoach = user.IsCoach,
        CoachExperience = user.CoachExperience,
        CoachStory = user.CoachStory,
        CoachVideoUrl = user.CoachVideoUrl,
        CoachVideoCoverUrl = Url(user.CoachVideoCoverPath),
        Roles = roles
    };

    public CoachProfileResponse ToCoachProfileResponse(AppUser coach) => new()
    {
        FullName = coach.FullName,
        Title = coach.Title,
        Experience = coach.CoachExperience,
        StoryParagraphs = CoachStory.Paragraphs(coach.CoachStory),
        AvatarUrl = Url(coach.AvatarPath),
        VideoUrl = coach.CoachVideoUrl,
        VideoCoverUrl = Url(coach.CoachVideoCoverPath)
    };

    // Profil ayarları: ad, unvan, biyografi, fotoğraf ve koç bölümü
    public AppUser Apply(UpdateProfileRequest request, AppUser user)
    {
        user.FullName = request.FullName;
        user.Title = request.Title;
        user.Bio = request.Bio;
        user.AvatarPath = request.AvatarPath;
        user.CoachExperience = request.CoachExperience;
        user.CoachStory = request.CoachStory;
        user.CoachVideoUrl = request.CoachVideoUrl;
        user.CoachVideoCoverPath = request.CoachVideoCoverPath;
        return user;
    }

    public LoginAttemptResponse ToResponse(LoginAttempt attempt) => new()
    {
        Id = attempt.Id,
        CreatedAt = attempt.CreatedAt,
        Result = attempt.Result,
        IpAddress = attempt.IpAddress,
        UserAgent = attempt.UserAgent,
        UserId = attempt.UserId,
        UserEmail = attempt.User?.Email,
        UserFullName = attempt.User?.FullName
    };
}
