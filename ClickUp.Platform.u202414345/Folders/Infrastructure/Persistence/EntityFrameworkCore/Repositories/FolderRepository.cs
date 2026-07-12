using ClickUp.Platform.u202414345.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Folders.Domain.Repositories;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace ClickUp.Platform.u202414345.Folders.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class FolderRepository(AppDbContext context)
    : BaseRepository<Folder>(context), IFolderRepository;