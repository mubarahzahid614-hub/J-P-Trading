using JPTrading.Client.Models;

namespace JPTrading.Client.Services;

public class CurrencyService
{
    private readonly ApiClient _api;
    private bool _loaded;

    public List<Country> Countries { get; } = new();

    // Placeholder until the real list arrives from the API
    public Country Selected { get; private set; } =
        new() { Name = "Japan", Currency = "JPY", RatePerJpy = 1, DutyPercent = 0 };

    public event Action? OnChange;

    public CurrencyService(ApiClient api) => _api = api;

    public async Task EnsureLoadedAsync()
    {
        if (!_loaded) await ReloadAsync();
    }

    public async Task ReloadAsync()
    {
        var res = await _api.GetAsync<List<Country>>("api/countries");
        if (!res.Ok || res.Data == null || res.Data.Count == 0) return;

        var previous = Selected.Name;

        Countries.Clear();
        Countries.AddRange(res.Data);

        Selected = Countries.FirstOrDefault(c => c.Name == previous)
                   ?? Countries.FirstOrDefault(c => c.Name == "Pakistan")
                   ?? Countries[0];

        _loaded = true;
        OnChange?.Invoke();
    }

    public void Select(string name)
    {
        var found = Countries.FirstOrDefault(c => c.Name == name);
        if (found != null) Selected = found;
    }

    public decimal Convert(decimal jpy, Country? country = null)
        => Math.Round(jpy * (country ?? Selected).RatePerJpy, 0);

    public decimal Duty(decimal jpy, Country? country = null)
    {
        var c = country ?? Selected;
        return Math.Round(Convert(jpy, c) * c.DutyPercent / 100m, 0);
    }

    public string Format(decimal jpy, Country? country = null)
        => $"{(country ?? Selected).Currency} {Convert(jpy, country):N0}";

    // TEMPORARY: the old admin rates page still uses these. Removed in Part B5-C.
    public void AddCountry(Country c) => Countries.Add(c);

    public void RemoveCountry(Country c)
    {
        if (Countries.Count > 1)
        {
            Countries.Remove(c);
            if (Selected == c) Selected = Countries[0];
        }
    }
}