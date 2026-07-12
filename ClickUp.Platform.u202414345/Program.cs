using ClickUp.Platform.u202414345.Shared.Domain.Repositories;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using ClickUp.Platform.u202414345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u202414345.Spaces.Application.Internal.QueryServices;
using ClickUp.Platform.u202414345.Spaces.Application.QueryServices;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Aggregates;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.ValueObjects;
using ClickUp.Platform.u202414345.Spaces.Domain.Repositories;
using ClickUp.Platform.u202414345.Spaces.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u202414345.Spaces.Application.Acl;
using ClickUp.Platform.u202414345.Folders.Application.CommandServices;
using ClickUp.Platform.u202414345.Folders.Application.Internal.CommandServices;
using ClickUp.Platform.u202414345.Folders.Domain.Repositories;
using ClickUp.Platform.u202414345.Folders.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using ClickUp.Platform.u202414345.Spaces.Interfaces.Acl;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Cortex.Mediator.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options =>
    options.LowercaseUrls = true);

builder.Services.AddControllers(options =>
    options.Conventions.Add(
        new KebabCaseRouteNamingConvention()));

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(connectionString)
        .UseSeeding((context, _) =>
        {
            if (context.Set<Space>().Any())
                return;

            context.Set<Space>().AddRange(
                new Space(
                    0,
                    4,
                    "school",
                    EState.Active,
                    "#AABBCC"),

                new Space(
                    0,
                    3,
                    "family",
                    EState.Inactive,
                    "#A52019"),

                new Space(
                    0,
                    2,
                    "friends",
                    EState.Active,
                    "#00913F"),

                new Space(
                    0,
                    6,
                    "sport",
                    EState.Active,
                    "#F5F5DC"));

            context.SaveChanges();
        });
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<
    ISpaceRepository,
    SpaceRepository>();

builder.Services.AddScoped<
    ISpaceQueryService,
    SpaceQueryService>();

builder.Services.AddScoped<
    IFolderRepository,
    FolderRepository>();

builder.Services.AddScoped<
    IFolderCommandService,
    FolderCommandService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddScoped<ISpacesContextFacade, SpacesContextFacade>();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "ClickUp Platform API",
            Version = "v1",
            Description = "RESTful API for ClickUp."
        });

    options.EnableAnnotations();
});

builder.Services.AddCortexMediator(
    [typeof(Program)]);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context =
        scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();