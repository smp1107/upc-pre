using ClickUp.Platform.u202414345.Spaces.Domain.Model.ValueObjects;
using ClickUp.Platform.u202414345.Shared.Domain.Model.Entities;

namespace ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;

public class Space : IAuditableEntity
{
    public int Id { get; private set; }

    public int WorkSpaceId { get; private set; }

    public string Name { get; private set; }

    public EState State { get; private set; }

    public string ColorTag { get; private set; }
    
    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Space(
        int id,
        int workSpaceId,
        string name,
        EState state,
        string colorTag)
    {
        Id = id;
        WorkSpaceId = workSpaceId;
        Name = name;
        State = state;
        ColorTag = colorTag;
    }
}