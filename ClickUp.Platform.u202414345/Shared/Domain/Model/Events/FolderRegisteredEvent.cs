namespace ClickUp.Platform.u202414345.Shared.Domain.Model.Events;

public class FolderRegisteredEvent(
    int spaceId,
    string name) : IEvent
{
    public int SpaceId { get; } = spaceId;

    public string Name { get; } = name;
}