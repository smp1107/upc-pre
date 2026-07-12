namespace ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Resources;

public record CreateFolderResource(
    int SpaceId,
    string Name,
    string Description,
    string VisibilityType,
    string CreatedBy,
    string GeneratedAt);