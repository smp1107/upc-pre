using ClickUp.Platform.u202414345.Folders.Domain.Model.Commands;
using ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Transform;

public static class CreateFolderCommandFromResourceAssembler
{
    public static CreateFolderCommand ToCommandFromResource(
        CreateFolderResource resource)
    {
        return new CreateFolderCommand(
            resource.SpaceId,
            resource.Name,
            resource.Description,
            resource.VisibilityType,
            resource.CreatedBy,
            resource.GeneratedAt);
    }
}