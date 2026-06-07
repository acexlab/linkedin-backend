using ProLink.Domain.Entities;

namespace ProLink.Application.Interfaces.Persistence;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<UserProfile> UserProfiles { get; }
    IRepository<RefreshToken> RefreshTokens { get; }
    IRepository<Role> Roles { get; }
    IRepository<UserRole> UserRoles { get; }
    IRepository<UserExperience> UserExperiences { get; }
    IRepository<UserEducation> UserEducations { get; }
    IRepository<UserSkill> UserSkills { get; }
    IRepository<UserCertification> UserCertifications { get; }
    IRepository<UserProject> UserProjects { get; }
    IRepository<UserLanguage> UserLanguages { get; }
    IRepository<ProfileView> ProfileViews { get; }
    IRepository<Post> Posts { get; }
    IRepository<PostMedia> PostMedia { get; }
    IRepository<PostReaction> PostReactions { get; }
    IRepository<Comment> Comments { get; }
    IRepository<SavedPost> SavedPosts { get; }
    IRepository<Connection> Connections { get; }
    IRepository<ConnectionRequest> ConnectionRequests { get; }
    IRepository<Follow> Follows { get; }
    IRepository<UserBlock> UserBlocks { get; }
    IRepository<Conversation> Conversations { get; }
    IRepository<ConversationParticipant> ConversationParticipants { get; }
    IRepository<Message> Messages { get; }
    IRepository<JobListing> JobListings { get; }
    IRepository<JobApplication> JobApplications { get; }
    IRepository<SavedJob> SavedJobs { get; }
    IRepository<Company> Companies { get; }
    IRepository<CompanyAdmin> CompanyAdmins { get; }
    IRepository<CompanyFollower> CompanyFollowers { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<Report> Reports { get; }
    IRepository<Hashtag> Hashtags { get; }
    IRepository<MessageReadReceipt> MessageReadReceipts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
