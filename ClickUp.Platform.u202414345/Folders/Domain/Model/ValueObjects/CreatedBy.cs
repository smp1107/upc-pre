namespace ClickUp.Platform.u202414345.Folders.Domain.Model.ValueObjects;

public record CreatedBy
{
    public string Value { get; }

    public CreatedBy(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Created by cannot be empty.",
                nameof(value));

        Value = value.Trim();
    }
}