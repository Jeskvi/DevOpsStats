using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;

/// <summary>
/// Provides methods for interacting with Azure DevOps work items within a specified organization and project.
/// </summary>
/// <remarks>This service requires a valid Azure DevOps personal access token (PAT) with appropriate permissions
/// to access work items. Instances of this class are intended to be used for operations scoped to a single organization
/// and project.</remarks>
public class AzureDevOpsService : IAzureDevOpsService
{
    private readonly string _org;
    private readonly string _project;
    private readonly string _pat;

    public AzureDevOpsService(string org, string project, string pat)
    {
        _org = org;
        _project = project;
        _pat = pat;
    }

    /// <summary>
    /// Creates and configures an <see cref="HttpClient"/> instance for calls to the Azure DevOps REST API.
    /// </summary>
    /// <returns></returns>
    private HttpClient CreateClient()
    {
        var client = new HttpClient();
        var token = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($":{_pat}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
        return client;
    }

    /// <summary>
    /// Gets the count of work items of a specified type within the configured Azure DevOps project.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public async Task<int> CountWorkItems(string type)
    {
        using var client = CreateClient();

        var url = $"https://dev.azure.com/{_org}/{_project}/_apis/wit/wiql?api-version=7.0";

        var wiql = new
        {
            query = $"SELECT [System.Id] FROM WorkItems WHERE [System.WorkItemType] = '{type}'"
        };

        var response = await client.PostAsJsonAsync(url, wiql);
        var json = JObject.Parse(await response.Content.ReadAsStringAsync());

        return json["workItems"]?.Count() ?? 0;
    }
}
