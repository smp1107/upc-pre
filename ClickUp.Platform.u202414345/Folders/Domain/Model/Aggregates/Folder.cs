using ClickUp.Platform.u202414345.Folders.Domain.Model.ValueObjects;
using ClickUp.Platform.u202414345.Shared.Domain.Model.Entities;

namespace ClickUp.Platform.u202414345.Folders.Domain.Model.Aggregates;

public class Folder : IAuditableEntity
{
    private Folder()
    {
        Name = string.Empty;
        Description = string.Empty;
        CreatedBy = null!;
    }
    
    public int Id { get; private set; }

    public int SpaceId { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public EVisibilityType VisibilityType { get; private set; }

    public CreatedBy CreatedBy { get; private set; }

    public DateTime GeneratedAt { get; private set; }

    public DateTimeOffset? CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Folder(
        int spaceId,
        string name,
        string description,
        EVisibilityType visibilityType,
        CreatedBy createdBy,
        DateTime generatedAt)
    {
        if (spaceId <= 0)
            throw new ArgumentException(
                "Space id must be positive.",
                nameof(spaceId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Name cannot be empty.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "Description cannot be empty.",
                nameof(description));

        if (generatedAt > DateTime.Now)
            throw new ArgumentException(
                "Generated at cannot be greater than the current date.",
                nameof(generatedAt));

        SpaceId = spaceId;
        Name = name.Trim();
        Description = description.Trim();
        VisibilityType = visibilityType;
        CreatedBy = createdBy;
        GeneratedAt = generatedAt;
    }
}