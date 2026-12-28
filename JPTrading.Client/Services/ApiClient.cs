using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace JPTrading.Client.Services;

public class TokenStore
{
    public string? Token { get; set; }
}

public class UploadResult
{
    public string Url { get; set; } = "";
}

public class ApiResult<T>
{
    public bool Ok { get; set; }
    public int Status { get; set; }
    public T? Data { get; set; }
    public string Error { get; set; } = "";
}

public class ApiClient
{
    private const string NetworkError = "Cannot reach the server. Please make sure the API is running.";
    private const string OtherError = "Something went wrong. Please try again.";

    private readonly HttpClient _http;
    private readonly TokenStore _tokens;

    public ApiClient(HttpClient http, TokenStore tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    public Task<ApiResult<T>> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url);

    public Task<ApiResult<T>> PostAsync<T>(string url, object? body = null) => SendAsync<T>(HttpMethod.Post, url, body);

    public Task<ApiResult<T>> PutAsync<T>(string url, object? body = null) => SendAsync<T>(HttpMethod.Put, url, body);

    public Task<ApiResult<bool>> DeleteAsync(string url) => SendAsync(HttpMethod.Delete, url);

    // For calls where a body is expected back
    public async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var res = await RawAsync(method, url, body);

            if (!res.IsSuccessStatusCode)
                return new ApiResult<T> { Ok = false, Status = (int)res.StatusCode, Error = await ReadError(res) };

            if (res.StatusCode == HttpStatusCode.NoContent)
                return new ApiResult<T> { Ok = true, Status = 204 };

            var data = await res.Content.ReadFromJsonAsync<T>();
            return new ApiResult<T> { Ok = true, Status = (int)res.StatusCode, Data = data };
        }
        catch (HttpRequestException)
        {
            return new ApiResult<T> { Ok = false, Error = NetworkError };
        }
        catch (Exception)
        {
            return new ApiResult<T> { Ok = false, Error = OtherError };
        }
    }

    // For calls where we only care if it worked
    public async Task<ApiResult<bool>> SendAsync(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var res = await RawAsync(method, url, body);

            if (!res.IsSuccessStatusCode)
                return new ApiResult<bool> { Ok = false, Status = (int)res.StatusCode, Error = await ReadError(res) };

            return new ApiResult<bool> { Ok = true, Status = (int)res.StatusCode, Data = true };
        }
        catch (HttpRequestException)
        {
            return new ApiResult<bool> { Ok = false, Error = NetworkError };
        }
        catch (Exception)
        {
            return new ApiResult<bool> { Ok = false, Error = OtherError };
        }
    }

    // "/uploads/abc.jpg" -> "https://localhost:7244/uploads/abc.jpg"
    public string AbsoluteUrl(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
        return new Uri(_http.BaseAddress!, path).ToString();
    }

    // The reverse: the database stores only "/uploads/abc.jpg"
    public string RelativeUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";
        var baseUrl = _http.BaseAddress!.ToString().TrimEnd('/');
        return url.StartsWith(baseUrl, StringComparison.OrdinalIgnoreCase) ? url[baseUrl.Length..] : url;
    }

    public async Task<ApiResult<UploadResult>> UploadAsync(string url, Stream stream, string fileName, string contentType)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);
            content.Add(fileContent, "file", fileName);

            using var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            if (!string.IsNullOrEmpty(_tokens.Token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokens.Token);

            using var res = await _http.SendAsync(req);

            if (!res.IsSuccessStatusCode)
                return new ApiResult<UploadResult> { Ok = false, Status = (int)res.StatusCode, Error = await ReadError(res) };

            var data = await res.Content.ReadFromJsonAsync<UploadResult>();
            return new ApiResult<UploadResult> { Ok = true, Status = (int)res.StatusCode, Data = data };
        }
        catch (HttpRequestException)
        {
            return new ApiResult<UploadResult> { Ok = false, Error = NetworkError };
        }
        catch (Exception)
        {
            return new ApiResult<UploadResult> { Ok = false, Error = OtherError };
        }
    }

    private async Task<HttpResponseMessage> RawAsync(HttpMethod method, string url, object? body)
    {
        var req = new HttpRequestMessage(method, url);

        if (!string.IsNullOrEmpty(_tokens.Token))
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokens.Token);

        if (body != null)
            req.Content = JsonContent.Create(body, body.GetType());

        return await _http.SendAsync(req);
    }

    private static async Task<string> ReadError(HttpResponseMessage res)
    {
        try
        {
            var json = await res.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(json))
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                        return m.GetString() ?? "";

                    if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in errs.EnumerateObject())
                            foreach (var item in prop.Value.EnumerateArray())
                                return item.GetString() ?? "";
                    }
                }
            }
        }
        catch
        {
            // fall through to the default messages below
        }

        return res.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Please login again.",
            HttpStatusCode.Forbidden => "You are not allowed to do this.",
            HttpStatusCode.NotFound => "Not found.",
            _ => OtherError
        };
    }
}