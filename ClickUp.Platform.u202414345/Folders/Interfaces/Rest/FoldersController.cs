using System.Net.Mime;
using ClickUp.Platform.u202414345.Folders.Application.CommandServices;
using ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Resources;
using ClickUp.Platform.u202414345.Folders.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ClickUp.Platform.u202414345.Folders.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Folder endpoints.")]
public class FoldersController(
    IFolderCommandService folderCommandService)
    : ControllerBase
{
    [HttpPost]
    [SwaggerOperation(
        "Create a folder",
        "Creates a folder associated with an existing workspace id.")]
    [SwaggerResponse(
        StatusCodes.Status201Created,
        "The folder was created successfully.",
        typeof(FolderResource))]
    [SwaggerResponse(
        StatusCodes.Status400BadRequest,
        "The request contains invalid information.")]
    public async Task<IActionResult> CreateFolder(
        CreateFolderResource resource,
        CancellationToken cancellationToken)
    {
        var command =
            CreateFolderCommandFromResourceAssembler
                .ToCommandFromResource(resource);

        var result = await folderCommandService.Handle(
            command,
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new
            {
                Error = result.Error?.ToString(),
                result.Message
            });
        }

        var folderResource =
            FolderResourceFromEntityAssembler
                .ToResourceFromEntity(result.Value!);

        return StatusCode(
            StatusCodes.Status201Created,
            folderResource);
    }
}