using BudgetInator.Shared.Models;

namespace BudgetInator.App.Services;

public interface IGoogleAuthService
{
    Task<GoogleUser?> GetCurrentUserAsync();

    Task<GoogleAccessToken?> RequestAccessTokenAsync();

    Task SignOutAsync();
}
