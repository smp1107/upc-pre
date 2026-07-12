namespace ClickUp.Platform.u202414345.Spaces.Interfaces.Acl;

public interface ISpacesContextFacade
{
    Task<bool> ExistsByWorkSpaceIdAsync(
        int workSpaceId,
        CancellationToken cancellationToken);
}