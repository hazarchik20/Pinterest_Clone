using Aplication.Abstraction.Persistance.Pin.Comment;
using Domain.Entities.Pin.Comment;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Pin;

public sealed class CommentRepository : RepositoryBase<Comment>, ICommentRepository
{
    public CommentRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Comment>> GetTopLevelByPinIdAsync(
        Guid pinId, int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.PinId == pinId && x.ParentCommentId == null && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.User)
            .Include(x => x.Replies.Where(r => !r.IsDeleted))
                .ThenInclude(x => x.User)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Comment>> GetRepliesAsync(
        Guid parentCommentId, int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.ParentCommentId == parentCommentId && !x.IsDeleted)
            .OrderBy(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.User)
            .ToListAsync(cancellationToken);

    public Task<int> CountByPinIdAsync(Guid pinId, CancellationToken cancellationToken = default)
        => DbSet.CountAsync(x => x.PinId == pinId && !x.IsDeleted, cancellationToken);

    public async Task SoftDeleteAsync(Guid commentId, Guid userId, CancellationToken cancellationToken = default)
    {
        var comment = await DbSet.FirstOrDefaultAsync(
            x => x.Id == commentId && x.UserId == userId && !x.IsDeleted,
            cancellationToken);

        if (comment is not null)
        {
            comment.IsDeleted = true;
            comment.UpdatedAt = DateTime.UtcNow;
        }
    }
}
