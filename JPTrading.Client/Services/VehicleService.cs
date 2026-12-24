using JPTrading.Client.Models;

namespace JPTrading.Client.Services;

public class VehicleService
{
    private readonly ApiClient _api;
    private List<Vehicle> _vehicles = new();

    public event Action? OnChange;

    public VehicleService(ApiClient api) => _api = api;

    // The list loaded by the last LoadAsync call
    public List<Vehicle> GetAll() => _vehicles;

    public Vehicle? GetById(int id) => _vehicles.FirstOrDefault(v => v.Id == id);

    // Returns null on success, or an error message
    public async Task<string?> LoadAsync()
    {
        var res = await _api.GetAsync<List<ApiVehicle>>("api/vehicles");
        if (!res.Ok || res.Data == null) return res.Error;

        _vehicles = res.Data.Select(ApiVehicle.ToVehicle).ToList();
        OnChange?.Invoke();
        return null;
    }

    // One vehicle with its auction sheet notes
    public async Task<(Vehicle? Vehicle, string? Error)> LoadOneAsync(int id)
    {
        var res = await _api.GetAsync<ApiVehicle>($"api/vehicles/{id}");
        if (!res.Ok || res.Data == null) return (null, res.Error);

        return (ApiVehicle.ToVehicle(res.Data), null);
    }

    // Admin: creates the vehicle if Id is 0, otherwise updates it
    public async Task<string?> SaveAsync(Vehicle v)
    {
        var body = ApiVehicle.FromVehicle(v);

        var res = v.Id == 0
            ? await _api.PostAsync<ApiVehicle>("api/vehicles", body)
            : await _api.PutAsync<ApiVehicle>($"api/vehicles/{v.Id}", body);

        if (!res.Ok) return res.Error;

        await LoadAsync();
        return null;
    }

    public async Task<string?> SetStatusAsync(int id, string status)
    {
        var res = await _api.SendAsync(HttpMethod.Patch, $"api/vehicles/{id}/status", new { status });
        return res.Ok ? null : res.Error;
    }

    public async Task<string?> DeleteAsync(int id)
    {
        var res = await _api.DeleteAsync($"api/vehicles/{id}");
        return res.Ok ? null : res.Error;
    }
}