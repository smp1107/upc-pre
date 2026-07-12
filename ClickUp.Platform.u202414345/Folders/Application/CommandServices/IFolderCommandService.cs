using ClickUp.Platform.u202414345.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Folders.Domain.Model.Commands;
using ClickUp.Platform.u202414345.Shared.Application.Model;

namespace ClickUp.Platform.u202414345.Folders.Application.CommandServices;

public interface IFolderCommandService
{
    Task<Result<Folder>> Handle(CreateFolderCommand command, CancellationToken cancellationToken);
}