using ClickUp.Platform.u202414345.Folders.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u202414345.Folders.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyFoldersConfiguration(
        this ModelBuilder builder)
    {
        builder.Entity<Folder>(folder =>
        {
            folder.HasKey(entity => entity.Id);

            folder.Property(entity => entity.Id)
                .ValueGeneratedOnAdd();

            folder.Property(entity => entity.SpaceId)
                .IsRequired();

            folder.Property(entity => entity.Name)
                .HasMaxLength(100)
                .IsRequired();

            folder.Property(entity => entity.Description)
                .HasMaxLength(500)
                .IsRequired();

            folder.Property(entity => entity.VisibilityType)
                .IsRequired();

            folder.Property(entity => entity.GeneratedAt)
                .IsRequired();

            folder.OwnsOne(entity => entity.CreatedBy, createdBy =>
            {
                createdBy.WithOwner()
                    .HasForeignKey("FolderId");

                createdBy.Property<int>("FolderId")
                    .HasColumnName("id");

                createdBy.Property(valueObject => valueObject.Value)
                    .HasColumnName("created_by")
                    .HasMaxLength(100)
                    .IsRequired();
            });
        });
    }
}