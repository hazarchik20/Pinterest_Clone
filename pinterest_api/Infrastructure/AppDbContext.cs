
using Domain.Entities.Board;
using Domain.Entities.Board.BoardPin;
using Domain.Entities.Board.BoardSection;
using Domain.Entities.Chat;
using Domain.Entities.Chat.ChatMember;
using Domain.Entities.Chat.Message;
using Domain.Entities.Follow;
using Domain.Entities.Follow.FollowRequest;
using Domain.Entities.Pin;
using Domain.Entities.Pin.Comment;
using Domain.Entities.Pin.PinLike;
using Domain.Entities.Pin.PinTag;
using Domain.Entities.Pin.PinTag.Tag;
using Domain.Entities.Pin.Report;
using Domain.Entities.User;
using Domain.Entities.User.Notification;
using Domain.Entities.User.UserBlock;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{

    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // User
        public DbSet<User> Users => Set<User>();
        public DbSet<UserSecurity> UserSecurities => Set<UserSecurity>();
        public DbSet<UserBlock> UserBlocks => Set<UserBlock>();
        public DbSet<Notification> Notifications => Set<Notification>();

        // Board
        public DbSet<Board> Boards => Set<Board>();
        public DbSet<BoardPin> BoardPins => Set<BoardPin>();
        public DbSet<BoardSection> BoardSections => Set<BoardSection>();

        // Chat
        public DbSet<Chat> Chats => Set<Chat>();
        public DbSet<ChatMember> ChatMembers => Set<ChatMember>();
        public DbSet<Message> Messages => Set<Message>();

        // Pin
        public DbSet<Pin> Pins => Set<Pin>();
        public DbSet<Report> Reports => Set<Report>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<PinLike> PinLikes => Set<PinLike>();
        public DbSet<PinTag> PinTags => Set<PinTag>();
        public DbSet<Tag> Tags => Set<Tag>();

        // Follow
        public DbSet<Follow> Follows => Set<Follow>();
        public DbSet<FollowRequest> FollowRequests => Set<FollowRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);
        }
    }


}
