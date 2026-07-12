using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Spaces.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u202414345.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class SpaceRepository(AppDbContext context)
    : BaseRepository<Space>(context), ISpaceRepository
{
    public async Task<Space?> FindByWorkSpaceIdAsync(
        int workSpaceId,
        CancellationToken cancellationToken)
    {
        return await Context.Set<Space>()
            .FirstOrDefaultAsync(
                space => space.WorkSpaceId == workSpaceId,
                cancellationToken);
    }
}