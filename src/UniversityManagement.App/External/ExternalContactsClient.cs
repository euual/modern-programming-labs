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
}
