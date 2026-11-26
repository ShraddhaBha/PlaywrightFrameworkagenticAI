using Microsoft.Playwright;

namespace agenticAIFrameworkPlaywright.API;

public sealed class ApiClient(IAPIRequestContext request)
{
	public Task<IAPIResponse> GetAsync(string path) => request.GetAsync(path);

	public Task<IAPIResponse> PostAsync(string path, object data) => request.PostAsync(path, new APIRequestContextOptions { DataObject = data });
}
