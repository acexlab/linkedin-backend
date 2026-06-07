using AutoMapper;
using ProLink.Application.DTOs.Admin;
using ProLink.Application.DTOs.Companies;
using ProLink.Application.DTOs.Feed;
using ProLink.Application.DTOs.Jobs;
using ProLink.Application.DTOs.Messaging;
using ProLink.Application.DTOs.Network;
using ProLink.Application.DTOs.Notification;
using ProLink.Application.DTOs.User;
using ProLink.Domain.Entities;

namespace ProLink.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<User, UserManagementDto>();

        CreateMap<UserProfile, UserProfileDto>();
        CreateMap<UserExperience, ExperienceDto>();
        CreateMap<UserEducation, EducationDto>();
        CreateMap<UserSkill, SkillDto>();
        CreateMap<UserCertification, CertificationDto>();
        CreateMap<UserProject, ProjectDto>();
        CreateMap<UserLanguage, LanguageDto>();

        CreateMap<Post, PostDto>();
        CreateMap<PostMedia, PostMediaDto>();
        CreateMap<Comment, CommentDto>();
        CreateMap<PostReaction, ReactionDto>();

        CreateMap<Connection, ConnectionDto>();
        CreateMap<ConnectionRequest, ConnectionRequestDto>();
        CreateMap<Follow, FollowDto>();

        CreateMap<Conversation, ConversationDto>();
        CreateMap<Message, MessageDto>();

        CreateMap<JobListing, JobListingDto>();
        CreateMap<JobApplication, ApplicationDto>();

        CreateMap<Company, CompanyDto>();

        CreateMap<Notification, NotificationDto>();

        CreateMap<Report, ReportDto>();
    }
}
