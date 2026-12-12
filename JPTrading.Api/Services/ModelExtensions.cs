using JPTrading.Api.Models;

namespace JPTrading.Api.Services;

public static class ModelExtensions
{
    public static string Title(this Vehicle v) => $"{v.Year} {v.Make} {v.Model}";
}