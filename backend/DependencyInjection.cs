using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProLink.Application.Interfaces;
using ProLink.Application.Interfaces.Persistence;
using ProLink.Application.Mappings;
using ProLink.Application.Options;
using ProLink.Application.Services;
using ProLink.Application.Services.Interfaces;
using ProLink.Application.Validators;
using ProLink.Domain.Entities;
using ProLink.Infrastructure.Data;
using ProLink.Infrastructure.External.Cache;
using ProLink.Infrastructure.External.EmailProvider;
using ProLink.Infrastructure.External.Storage;
using ProLink.Infrastructure.Repositories;
using ProLink.Infrastructure.Repositories.Interfaces;
using SendGrid;
using IUnitOfWork = ProLink.Application.Interfaces.Persistence.IUnitOfWork;
using InfrastructureUnitOfWork = ProLink.Infrastructure.Repositories.Interfaces.IUnitOfWork;

namespace ProLink.Backend;

public static class DependencyInjection
{
    public static IServiceCollection AddBackendServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Application layer settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddAutoMapper(typeof(AutoMapperProfile));
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        // Infrastructure - Database
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<ProLinkDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 30))));

        // Infrastructure - Identity
        services.AddIdentityCore<User>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<Role>()
            .AddEntityFrameworkStores<ProLinkDbContext>();

        // Repositories & Unit Of Work
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<UnitOfWork>();
        services.AddScoped<InfrastructureUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UnitOfWork>());

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IFeedService, FeedService>();
        services.AddScoped<INetworkService, NetworkService>();
        services.AddScoped<IMessagingService, MessagingService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IMediaService, MediaService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddHttpClient<IRazorpayService, RazorpayService>();

        // External Providers
        services.AddSingleton<ISendGridClient>(_ =>
        {
            var apiKey = configuration["SendGrid:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                apiKey = "SG.placeholder_key_for_development";
            }
            return new SendGridClient(apiKey);
        });
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<IStorageService, LocalStorageService>();
        services.AddSingleton<ICacheService, RedisCacheService>();

        return services;
    }
}
