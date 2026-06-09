using ProLink.Application.Interfaces.Persistence;
using ProLink.Domain.Entities;
using ProLink.Infrastructure.Data;
using ProLink.Infrastructure.Repositories.Interfaces;
using InfrastructureUnitOfWork = ProLink.Infrastructure.Repositories.Interfaces.IUnitOfWork;

namespace ProLink.Infrastructure.Repositories;

public class UnitOfWork : InfrastructureUnitOfWork, ProLink.Application.Interfaces.Persistence.IUnitOfWork
{
    private readonly ProLinkDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    private IUserRepository? _users;
    private IPostRepository? _posts;
    private IRepository<UserProfile>? _userProfiles;
    private IRepository<RefreshToken>? _refreshTokens;
    private IRepository<Role>? _roles;
    private IRepository<UserRole>? _userRoles;
    private IRepository<UserExperience>? _userExperiences;
    private IRepository<UserEducation>? _userEducations;
    private IRepository<UserSkill>? _userSkills;
    private IRepository<UserCertification>? _userCertifications;
    private IRepository<UserProject>? _userProjects;
    private IRepository<UserLanguage>? _userLanguages;
    private IRepository<ProfileView>? _profileViews;
    private IRepository<PostMedia>? _postMedia;
    private IRepository<PostReaction>? _postReactions;
    private IRepository<Comment>? _comments;
    private IRepository<SavedPost>? _savedPosts;
    private IRepository<Connection>? _connections;
    private IRepository<ConnectionRequest>? _connectionRequests;
    private IRepository<Follow>? _follows;
    private IRepository<UserBlock>? _userBlocks;
    private IRepository<Conversation>? _conversations;
    private IRepository<ConversationParticipant>? _conversationParticipants;
    private IRepository<Message>? _messages;
    private IRepository<JobListing>? _jobListings;
    private IRepository<JobApplication>? _jobApplications;
    private IRepository<SavedJob>? _savedJobs;
    private IRepository<Company>? _companies;
    private IRepository<CompanyAdmin>? _companyAdmins;
    private IRepository<CompanyFollower>? _companyFollowers;
    private IRepository<Notification>? _notifications;
    private IRepository<Report>? _reports;
    private IRepository<Hashtag>? _hashtags;
    private IRepository<MessageReadReceipt>? _messageReadReceipts;

    public UnitOfWork(ProLinkDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IPostRepository Posts => _posts ??= new PostRepository(_context);

    IRepository<User> ProLink.Application.Interfaces.Persistence.IUnitOfWork.Users => Users;
    IRepository<Post> ProLink.Application.Interfaces.Persistence.IUnitOfWork.Posts => Posts;

    public IRepository<UserProfile> UserProfiles => _userProfiles ??= CreateRepository<UserProfile>();
    public IRepository<RefreshToken> RefreshTokens => _refreshTokens ??= CreateRepository<RefreshToken>();
    public IRepository<Role> Roles => _roles ??= CreateRepository<Role>();
    public IRepository<UserRole> UserRoles => _userRoles ??= CreateRepository<UserRole>();
    public IRepository<UserExperience> UserExperiences => _userExperiences ??= CreateRepository<UserExperience>();
    public IRepository<UserEducation> UserEducations => _userEducations ??= CreateRepository<UserEducation>();
    public IRepository<UserSkill> UserSkills => _userSkills ??= CreateRepository<UserSkill>();
    public IRepository<UserCertification> UserCertifications => _userCertifications ??= CreateRepository<UserCertification>();
    public IRepository<UserProject> UserProjects => _userProjects ??= CreateRepository<UserProject>();
    public IRepository<UserLanguage> UserLanguages => _userLanguages ??= CreateRepository<UserLanguage>();
    public IRepository<ProfileView> ProfileViews => _profileViews ??= CreateRepository<ProfileView>();
    public IRepository<PostMedia> PostMedia => _postMedia ??= CreateRepository<PostMedia>();
    public IRepository<PostReaction> PostReactions => _postReactions ??= CreateRepository<PostReaction>();
    public IRepository<Comment> Comments => _comments ??= CreateRepository<Comment>();
    public IRepository<SavedPost> SavedPosts => _savedPosts ??= CreateRepository<SavedPost>();
    public IRepository<Connection> Connections => _connections ??= CreateRepository<Connection>();
    public IRepository<ConnectionRequest> ConnectionRequests => _connectionRequests ??= CreateRepository<ConnectionRequest>();
    public IRepository<Follow> Follows => _follows ??= CreateRepository<Follow>();
    public IRepository<UserBlock> UserBlocks => _userBlocks ??= CreateRepository<UserBlock>();
    public IRepository<Conversation> Conversations => _conversations ??= CreateRepository<Conversation>();
    public IRepository<ConversationParticipant> ConversationParticipants => _conversationParticipants ??= CreateRepository<ConversationParticipant>();
    public IRepository<Message> Messages => _messages ??= CreateRepository<Message>();
    public IRepository<JobListing> JobListings => _jobListings ??= CreateRepository<JobListing>();
    public IRepository<JobApplication> JobApplications => _jobApplications ??= CreateRepository<JobApplication>();
    public IRepository<SavedJob> SavedJobs => _savedJobs ??= CreateRepository<SavedJob>();
    public IRepository<Company> Companies => _companies ??= CreateRepository<Company>();
    public IRepository<CompanyAdmin> CompanyAdmins => _companyAdmins ??= CreateRepository<CompanyAdmin>();
    public IRepository<CompanyFollower> CompanyFollowers => _companyFollowers ??= CreateRepository<CompanyFollower>();
    public IRepository<Notification> Notifications => _notifications ??= CreateRepository<Notification>();
    public IRepository<Report> Reports => _reports ??= CreateRepository<Report>();
    public IRepository<Hashtag> Hashtags => _hashtags ??= CreateRepository<Hashtag>();
    public IRepository<MessageReadReceipt> MessageReadReceipts => _messageReadReceipts ??= CreateRepository<MessageReadReceipt>();

    public IGenericRepository<T> Repository<T>() where T : class
    {
        var type = typeof(T);
        if (_repositories.TryGetValue(type, out var repository))
        {
            return (IGenericRepository<T>)repository;
        }

        var genericRepository = new GenericRepository<T>(_context);
        _repositories[type] = genericRepository;
        return genericRepository;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    private GenericRepository<TEntity> CreateRepository<TEntity>() where TEntity : class
    {
        return new GenericRepository<TEntity>(_context);
    }
}
