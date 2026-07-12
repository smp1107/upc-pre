namespace ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Resources;

public record FolderResource(
    int Id,
    int SpaceId,
    string Name,
    string Description,
    string VisibilityType,
    string CreatedBy,
    string GeneratedAt);