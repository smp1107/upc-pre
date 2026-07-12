using ClickUp.Platform.u202414345.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Transform;

public static class FolderResourceFromEntityAssembler
{
    public static FolderResource ToResourceFromEntity(
        Folder entity)
    {
        return new FolderResource(
            entity.Id,
            entity.SpaceId,
            entity.Name,
            entity.Description,
            entity.VisibilityType
                .ToString()
                .ToUpperInvariant(),
            entity.CreatedBy.Value,
            entity.GeneratedAt.ToString(
                "yyyy-MM-dd HH:mm:ss"));
    }
}