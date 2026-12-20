using Aplication.Abstraction.Persistance.User;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.User;
using Domain.Entities.User;

public sealed class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public Task<User?> GetByEmailWithSecurityAsync(string email, CancellationToken cancellationToken = default)
        => DbSet.Include(x => x.Security)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(x => x.UserName == userName, cancellationToken);

    public Task<User?> GetByGoogleSubjectWithSecurityAsync(string googleSubject, CancellationToken cancellationToken = default)
        => DbSet.Include(x => x.Security)
            .FirstOrDefaultAsync(x => x.GoogleSubject == googleSubject, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(x => x.Email == email, cancellationToken);

    public Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(x => x.UserName == userName, cancellationToken);
}
