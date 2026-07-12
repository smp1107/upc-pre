using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using ClickUp.Platform.u202414345.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using ClickUp.Platform.u202414345.Folders.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
  
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplySpacesConfiguration();
        builder.ApplyFoldersConfiguration();
        builder.UseSnakeCaseNamingConvention();
    }
}