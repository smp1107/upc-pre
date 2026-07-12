namespace ClickUp.Platform.u202414345.Spaces.Interfaces.Rest.Resources;

public record SpaceResource(
    int Id,
    int WorkSpaceId,
    string Name,
    string State,
    string ColorTag);