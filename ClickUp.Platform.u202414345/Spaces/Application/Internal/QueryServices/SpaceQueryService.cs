using ClickUp.Platform.u202414345.Spaces.Application.QueryServices;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Queries;
using ClickUp.Platform.u202414345.Spaces.Domain.Repositories;

namespace ClickUp.Platform.u202414345.Spaces.Application.Internal.QueryServices;

public class SpaceQueryService(
    ISpaceRepository spaceRepository) : ISpaceQueryService
{
    public async Task<IEnumerable<Space>> Handle(
        GetAllSpacesQuery query,
        CancellationToken cancellationToken)
    {
        return await spaceRepository.ListAsync(cancellationToken);
    }
}