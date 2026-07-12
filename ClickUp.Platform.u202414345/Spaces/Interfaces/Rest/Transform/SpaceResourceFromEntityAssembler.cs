using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Spaces.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u202414345.Spaces.Interfaces.Rest.Transform;

public static class SpaceResourceFromEntityAssembler
{
    public static SpaceResource ToResourceFromEntity(Space entity)
    {
        return new SpaceResource(
            entity.Id,
            entity.WorkSpaceId,
            entity.Name,
            entity.State.ToString().ToUpperInvariant(),
            entity.ColorTag);
    }
}