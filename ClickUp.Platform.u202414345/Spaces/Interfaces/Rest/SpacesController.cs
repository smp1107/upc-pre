using System.Net.Mime;
using ClickUp.Platform.u202414345.Spaces.Application.QueryServices;
using ClickUp.Platform.u202414345.Spaces.Domain.Model.Queries;
using ClickUp.Platform.u202414345.Spaces.Interfaces.Rest.Resources;
using ClickUp.Platform.u202414345.Spaces.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ClickUp.Platform.u202414345.Spaces.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Space endpoints.")]
public class SpacesController(
    ISpaceQueryService spaceQueryService) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(
        "Get all spaces",
        "Returns all spaces stored in the database.")]
    [SwaggerResponse(
        StatusCodes.Status200OK,
        "The spaces were returned successfully.",
        typeof(IEnumerable<SpaceResource>))]
    public async Task<IActionResult> GetAllSpaces(
        CancellationToken cancellationToken)
    {
        var query = new GetAllSpacesQuery();

        var spaces = await spaceQueryService.Handle(
            query,
            cancellationToken);

        var resources = new List<SpaceResource>();

        foreach (var space in spaces)
        {
            var resource =
                SpaceResourceFromEntityAssembler
                    .ToResourceFromEntity(space);

            resources.Add(resource);
        }

        return Ok(resources);
    }
}