using ClickUp.Platform.u202414345.Shared.Domain.Repositories;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;

namespace ClickUp.Platform.u202414345.Spaces.Domain.Repositories;

public interface ISpaceRepository : IBaseRepository<Space>
{
    Task<Space?> FindByWorkSpaceIdAsync(
        int workSpaceId,
        CancellationToken cancellationToken);
}