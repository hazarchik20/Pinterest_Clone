using Aplication.Abstraction.Persistance.Pin.PinTag.Tag;
using Domain.Entities.Pin.PinTag.Tag;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Pin;

public sealed class TagRepository : RepositoryBase<Tag>, ITagRepository
{
    public TagRepository(AppDbContext context) : base(context) { }

    public Task<Tag?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

    public async Task<IReadOnlyList<Tag>> SearchByNameAsync(
        string searchText, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.Name.Contains(searchText))
            .OrderBy(x => x.Name)
            .Take(Math.Max(0, take))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Tag>> GetPopularAsync(int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .OrderByDescending(x => x.PinTags.Count)
            .ThenBy(x => x.Name)
            .Take(Math.Max(0, take))
            .ToListAsync(cancellationToken);
}
