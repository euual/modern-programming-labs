using System.Net.Http.Json;

namespace UniversityManagement.App.External;

public class ExternalContactsClient
{
    private readonly HttpClient _httpClient;

    public ExternalContactsClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public Task<ExternalUser?> GetUserAsync(int id, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return _httpClient.GetFromJsonAsync<ExternalUser>($"users/{id}", token);
    }

    // Independent requests are started together and awaited with Task.WhenAll
    public async Task<List<ExternalUser>> GetUsersAsync(IEnumerable<int> ids, CancellationToken token)
    {
        var tasks = ids.Select(id => GetUserAsync(id, token));
        ExternalUser?[] users = await Task.WhenAll(tasks);
        return users.OfType<ExternalUser>().ToList();
    }

    // One request after another, for comparison
    public async Task<List<ExternalUser>> GetUsersSequentiallyAsync(IEnumerable<int> ids, CancellationToken token)
    {
        var users = new List<ExternalUser>();
        foreach (var id in ids)
        {
            var user = await GetUserAsync(id, token);
            if (user is not null)
                users.Add(user);
        }
        return users;
    }
}
