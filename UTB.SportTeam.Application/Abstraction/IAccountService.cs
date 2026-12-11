using UTB.SportTeam.Application.ViewModels;

namespace UTB.SportTeam.Application.Abstraction
{
    /// <summary>
    /// Prihlaseni, odhlaseni a registrace. Implementace je v Infrastructure (pouziva ASP.NET Identity).
    /// </summary>
    public interface IAccountService
    {
        Task<bool> LoginAsync(LoginViewModel model);
        Task LogoutAsync();

        // vraci seznam chyb - prazdny seznam znamena uspech
        Task<IList<string>> RegisterAsync(RegisterViewModel model);
    }
}
