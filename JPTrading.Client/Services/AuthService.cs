using Microsoft.JSInterop;

namespace JPTrading.Client.Services;

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public string Role { get; set; } = "Buyer";
}

public class AuthResponse
{
    public string Token { get; set; } = "";
    public AppUser User { get; set; } = new();
}

public class AuthService
{
    private const string StorageKey = "jp_auth_token";

    private readonly ApiClient _api;
    private readonly TokenStore _tokens;
    private readonly IJSRuntime _js;

    public AppUser? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser != null;
    public event Action? OnChange;

    // TEMPORARY: old admin pages still use these. Removed in Part B5-C.
    public List<AppUser> Buyers { get; } = new();
    public void RemoveBuyer(string email) { }

    public AuthService(ApiClient api, TokenStore tokens, IJSRuntime js)
    {
        _api = api;
        _tokens = tokens;
        _js = js;
    }

    // Runs once when the app starts: restores the login after a browser refresh
    public async Task InitializeAsync()
    {
        try
        {
            var token = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (string.IsNullOrEmpty(token)) return;

            _tokens.Token = token;
            var res = await _api.GetAsync<AppUser>("api/auth/me");

            if (res.Ok && res.Data != null)
                CurrentUser = res.Data;
            else if (res.Status == 401)
                await ClearSessionAsync();
        }
        catch
        {
            // storage not available, user simply stays logged out
        }
    }

    // Returns null on success, or an error message
    public async Task<string?> LoginAsync(string email, string password)
    {
        var res = await _api.PostAsync<AuthResponse>("api/auth/login", new { email, password });
        if (!res.Ok || res.Data == null) return res.Error;

        await SetSessionAsync(res.Data);
        return null;
    }

    public async Task<string?> RegisterAsync(string fullName, string email, string country, string password)
    {
        var res = await _api.PostAsync<AuthResponse>("api/auth/register", new { fullName, email, country, password });
        if (!res.Ok || res.Data == null) return res.Error;

        await SetSessionAsync(res.Data);
        return null;
    }

    public async Task LogoutAsync()
    {
        await ClearSessionAsync();
        OnChange?.Invoke();
    }

    private async Task SetSessionAsync(AuthResponse data)
    {
        _tokens.Token = data.Token;
        CurrentUser = data.User;

        try { await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, data.Token); }
        catch { }

        OnChange?.Invoke();
    }

    private async Task ClearSessionAsync()
    {
        _tokens.Token = null;
        CurrentUser = null;

        try { await _js.InvokeVoidAsync("localStorage.removeItem", StorageKey); }
        catch { }
    }
}