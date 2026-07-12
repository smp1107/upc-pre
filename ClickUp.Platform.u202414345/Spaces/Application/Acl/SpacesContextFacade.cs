using ClickUp.Platform.u202414345.Spaces.Domain.Repositories;
using ClickUp.Platform.u202414345.Spaces.Interfaces.Acl;

namespace ClickUp.Platform.u202414345.Spaces.Application.Acl;

public class SpacesContextFacade(
    ISpaceRepository spaceRepository)
    : ISpacesContextFacade
{
    public async Task<bool> ExistsByWorkSpaceIdAsync(
        int workSpaceId,
        CancellationToken cancellationToken)
    {
        var space =
            await spaceRepository.FindByWorkSpaceIdAsync(
                workSpaceId,
                cancellationToken);

        return space is not null;
    }
}