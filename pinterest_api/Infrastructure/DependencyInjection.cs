
using Aplication.Abstraction.Persistance.Board;
using Aplication.Abstraction.Persistance.Chat;
using Aplication.Abstraction.Persistance.Chat.Message;
using Aplication.Abstraction.Persistance.Follow;
using Aplication.Abstraction.Persistance.Follow.FollowRequest;
using Aplication.Abstraction.Persistance.Pin;
using Aplication.Abstraction.Persistance.Pin.Comment;
using Aplication.Abstraction.Persistance.Pin.PinLike;
using Aplication.Abstraction.Persistance.Pin.PinTag;
using Aplication.Abstraction.Persistance.Pin.PinTag.Tag;
using Aplication.Abstraction.Persistance.Pin.Report;
using Aplication.Abstraction.Persistance.User;
using Aplication.Abstraction.Persistance.User.Notification;
using Aplication.Abstraction.Persistance.User.UserBlock;
using Application.Abstractions.Authentication;
using Application.Abstractions.Persistence;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Repositories.Board;
using Infrastructure.Persistence.Repositories.Chat;
using Infrastructure.Persistence.Repositories.Follow;
using Infrastructure.Persistence.Repositories.Pin;
using Infrastructure.Persistence.Repositories.User;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

// Додай namespace, у якому знаходяться JwtOptions.

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultLocalConnection")));

        // JWT Options
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Issuer),
                "JWT Issuer is required.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Audience),
                "JWT Audience is required.")
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Secret) &&
                           Encoding.UTF8.GetByteCount(options.Secret) >= 32,
                "JWT Secret must contain at least 32 UTF-8 bytes.")
            .Validate(
                options => options.ExpirationMinutes > 0,
                "JWT expiration must be greater than zero.")
            .ValidateOnStart();

        // Base Repository
        services.AddScoped(
            typeof(IRepositoryBase<>),
            typeof(RepositoryBase<>));

        // User
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserBlockRepository, UserBlockRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // Board
        services.AddScoped<IBoardRepository, BoardRepository>();

        // Chat
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();

        // Follow
        services.AddScoped<IFollowRepository, FollowRepository>();
        services.AddScoped<IFollowRequestRepository, FollowRequestRepository>();

        // Pin
        services.AddScoped<IPinRepository, PinRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IPinLikeRepository, PinLikeRepository>();
        services.AddScoped<IPinTagRepository, PinTagRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();

        return services;
    }
}
