using JPTrading.Client.Models;

namespace JPTrading.Client.Services;

public class ShopApi
{
    private readonly ApiClient _api;

    public int UnreadCount { get; private set; }
    public event Action? OnChange;

    public ShopApi(ApiClient api) => _api = api;

    private static string? Err<T>(ApiResult<T> r) => r.Ok ? null : r.Error;

    private class UnreadResult { public int Count { get; set; } }
    private class SentResult { public int Sent { get; set; } }

    // ---------- Orders ----------
    public Task<ApiResult<Order>> CreateOrderAsync(int vehicleId, string country)
        => _api.PostAsync<Order>("api/orders", new { vehicleId, country });

    public async Task<List<Order>> MyOrdersAsync()
        => (await _api.GetAsync<List<Order>>("api/orders/mine")).Data ?? new();

    public async Task<Order?> GetOrderAsync(int id)
        => (await _api.GetAsync<Order>($"api/orders/{id}")).Data;

    public async Task<List<Order>> AllOrdersAsync()
        => (await _api.GetAsync<List<Order>>("api/orders")).Data ?? new();

    public async Task<string?> SetOrderStatusAsync(int id, string status)
        => Err(await _api.SendAsync(HttpMethod.Patch, $"api/orders/{id}/status", new { status }));

    // ---------- Notifications ----------
    public async Task<List<Notification>> MyNotificationsAsync()
        => (await _api.GetAsync<List<Notification>>("api/notifications/mine")).Data ?? new();

    public async Task RefreshUnreadAsync()
    {
        var res = await _api.GetAsync<UnreadResult>("api/notifications/unread-count");
        if (res.Ok && res.Data != null)
        {
            UnreadCount = res.Data.Count;
            OnChange?.Invoke();
        }
    }

    public async Task MarkReadAsync(int id)
    {
        await _api.SendAsync(HttpMethod.Post, $"api/notifications/{id}/read");
        await RefreshUnreadAsync();
    }

    public async Task MarkAllReadAsync()
    {
        await _api.SendAsync(HttpMethod.Post, "api/notifications/read-all");
        await RefreshUnreadAsync();
    }

    public async Task<(int Sent, string? Error)> SendNotificationAsync(string target, string title, string message)
    {
        var res = await _api.PostAsync<SentResult>("api/notifications/send", new { target, title, message });
        return res.Ok ? (res.Data?.Sent ?? 0, null) : (0, res.Error);
    }

    // ---------- Inquiries ----------
    public async Task<List<Inquiry>> MyInquiriesAsync()
        => (await _api.GetAsync<List<Inquiry>>("api/inquiries/mine")).Data ?? new();

    public async Task<string?> SendInquiryAsync(string subject, string message)
        => Err(await _api.SendAsync(HttpMethod.Post, "api/inquiries", new { subject, message }));

    public async Task<List<Inquiry>> AllInquiriesAsync()
        => (await _api.GetAsync<List<Inquiry>>("api/inquiries")).Data ?? new();

    public async Task<string?> ReplyAsync(int id, string reply)
        => Err(await _api.SendAsync(HttpMethod.Post, $"api/inquiries/{id}/reply", new { reply }));

    // ---------- Reviews ----------
    public async Task<List<Review>> MyReviewsAsync()
        => (await _api.GetAsync<List<Review>>("api/reviews/mine")).Data ?? new();

    public async Task<string?> AddReviewAsync(int orderId, int rating, string comment)
        => Err(await _api.SendAsync(HttpMethod.Post, "api/reviews", new { orderId, rating, comment }));

    public async Task<List<Review>> AllReviewsAsync()
        => (await _api.GetAsync<List<Review>>("api/reviews")).Data ?? new();

    // ---------- Bank ----------
    public async Task<BankInfo> GetBankAsync()
        => (await _api.GetAsync<BankInfo>("api/bank")).Data ?? new BankInfo();

    public async Task<string?> SaveBankAsync(BankInfo bank)
        => Err(await _api.SendAsync(HttpMethod.Put, "api/bank", bank));

    // ---------- Countries (admin) ----------
    public async Task<string?> AddCountryAsync(Country c)
        => Err(await _api.SendAsync(HttpMethod.Post, "api/countries",
            new { name = c.Name, currency = c.Currency, ratePerJpy = c.RatePerJpy, dutyPercent = c.DutyPercent }));

    public async Task<string?> UpdateCountryAsync(Country c)
        => Err(await _api.SendAsync(HttpMethod.Put, $"api/countries/{c.Id}",
            new { name = c.Name, currency = c.Currency, ratePerJpy = c.RatePerJpy, dutyPercent = c.DutyPercent }));

    public async Task<string?> DeleteCountryAsync(int id)
        => Err(await _api.DeleteAsync($"api/countries/{id}"));

    // ---------- Admin ----------
    public async Task<AdminStats> GetStatsAsync()
        => (await _api.GetAsync<AdminStats>("api/admin/stats")).Data ?? new AdminStats();

    public async Task<List<BuyerSummary>> GetUsersAsync()
        => (await _api.GetAsync<List<BuyerSummary>>("api/admin/users")).Data ?? new();

    public async Task<string?> RemoveUserAsync(int id)
        => Err(await _api.DeleteAsync($"api/admin/users/{id}"));
}