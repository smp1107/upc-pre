namespace ClickUp.Platform.u202414345.Folders.Domain.Model.Commands;

public record CreateFolderCommand(
    int SpaceId,
    string Name,
    string Description,
    string VisibilityType,
    string CreatedBy,
    string GeneratedAt);