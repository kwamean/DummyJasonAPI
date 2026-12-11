using Microsoft.Playwright;
using System.Text.Json;


namespace DummyAPITestAssessment.Helper
{
    public sealed class APIHelper
    {
        private readonly IAPIRequestContext _requestContext;

        public APIHelper(IAPIRequestContext requestContext)
        {
            _requestContext = requestContext;
        }
        public Task<IAPIResponse> GetAsync(string path)
        {
            return _requestContext.GetAsync(path);
        }

        public Task<IAPIResponse> PostAsync(string path, object payload)
        {
            return SendJsonAsync(HttpMethod.Post, path, payload);
        }

        public Task<IAPIResponse> PutAsync(string path, object payload)
        {
            return SendJsonAsync(HttpMethod.Put, path, payload);
        }

        public Task<IAPIResponse> PatchAsync(string path, object payload)
        {
            return SendJsonAsync(HttpMethod.Patch, path, payload);
        }

        public Task<IAPIResponse> DeleteAsync(string path)
        {
            return _requestContext.DeleteAsync(path);
        }

        private async Task<IAPIResponse> SendJsonAsync(HttpMethod method, string path, object payload)
        {
            var options = new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(payload),
                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "application/json"
                }
            };

            return method.Method switch
            {
                "POST" => await _requestContext.PostAsync(path, options),
                "PUT" => await _requestContext.PutAsync(path, options),
                "PATCH" => await _requestContext.PatchAsync(path, options),
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
            };
        }
    }
}
