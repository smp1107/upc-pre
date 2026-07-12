using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u202414345.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplySpacesConfiguration(
        this ModelBuilder builder)
    {
        builder.Entity<Space>().HasKey(space => space.Id);

        builder.Entity<Space>()
            .Property(space => space.Id)
            .ValueGeneratedOnAdd();

        builder.Entity<Space>()
            .Property(space => space.WorkSpaceId)
            .IsRequired();

        builder.Entity<Space>()
            .Property(space => space.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Entity<Space>()
            .Property(space => space.State)
            .IsRequired();

        builder.Entity<Space>()
            .Property(space => space.ColorTag)
            .HasMaxLength(7)
            .IsRequired();
    }
}