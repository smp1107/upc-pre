using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Queries;

namespace ClickUp.Platform.u202414345.Spaces.Application.QueryServices;

public interface ISpaceQueryService
{
    Task<IEnumerable<Space>> Handle(
        GetAllSpacesQuery query,
        CancellationToken cancellationToken);
}