public interface IAzureDevOpsService
{
    /// <summary>
    /// Gets the count of work items of a specified type within the configured Azure DevOps project.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    Task<int> CountWorkItems(string type);
}
