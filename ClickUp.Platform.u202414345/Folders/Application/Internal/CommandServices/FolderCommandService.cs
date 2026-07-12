using System.Globalization;
using ClickUp.Platform.u202414345.Folders.Application.CommandServices;
using ClickUp.Platform.u202414345.Folders.Domain.Model;
using ClickUp.Platform.u202414345.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Folders.Domain.Model.Commands;
using ClickUp.Platform.u202414345.Folders.Domain.Model.ValueObjects;
using ClickUp.Platform.u202414345.Folders.Domain.Repositories;
using ClickUp.Platform.u202414345.Shared.Application.Model;
using ClickUp.Platform.u202414345.Shared.Domain.Repositories;
using ClickUp.Platform.u202414345.Spaces.Interfaces.Acl;
using ClickUp.Platform.u202414345.Shared.Domain.Model.Events;
using Cortex.Mediator;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u202414345.Folders.Application.Internal.CommandServices;

public class FolderCommandService(
    IFolderRepository folderRepository,
    IUnitOfWork unitOfWork,
    ISpacesContextFacade spacesContextFacade,
    IMediator domainEventPublisher)
    : IFolderCommandService
{
    public async Task<Result<Folder>> Handle(
        CreateFolderCommand command,
        CancellationToken cancellationToken)
    {
        var spaceExists =
            await spacesContextFacade.ExistsByWorkSpaceIdAsync(
                command.SpaceId,
                cancellationToken);

        if (!spaceExists)
        {
            return Result<Folder>.Failure(
                FoldersError.InvalidSpaceId,
                "The provided space id does not exist.");
        }

        if (!Enum.TryParse<EVisibilityType>(
                command.VisibilityType,
                true,
                out var visibilityType))
        {
            return Result<Folder>.Failure(
                FoldersError.InvalidVisibilityType,
                "The visibility type is invalid.");
        }

        var dateIsValid = DateTime.TryParseExact(
            command.GeneratedAt,
            "yyyy-MM-dd HH:mm:ss",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var generatedAt);

        if (!dateIsValid || generatedAt > DateTime.Now)
        {
            return Result<Folder>.Failure(
                FoldersError.InvalidGeneratedAt,
                "Generated at must use yyyy-MM-dd HH:mm:ss and cannot be in the future.");
        }

        try
        {
            var createdBy =
                new CreatedBy(command.CreatedBy);

            var folder = new Folder(
                command.SpaceId,
                command.Name,
                command.Description,
                visibilityType,
                createdBy,
                generatedAt);

            await folderRepository.AddAsync(
                folder,
                cancellationToken);

            await unitOfWork.CompleteAsync(
                cancellationToken);

            return Result<Folder>.Success(folder);
        }
        catch (ArgumentException exception)
        {
            return Result<Folder>.Failure(
                FoldersError.InvalidFolderData,
                exception.Message);
        }
        catch (DbUpdateException)
        {
            return Result<Folder>.Failure(
                FoldersError.DatabaseError,
                "The folder could not be stored.");
        }
    }
}