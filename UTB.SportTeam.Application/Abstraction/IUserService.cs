using UTB.SportTeam.Application.ViewModels;

namespace UTB.SportTeam.Application.Abstraction
{
    /// <summary>
    /// Sprava uzivatelu adminem. Implementace je v Infrastructure (ASP.NET Identity).
    /// </summary>
    public interface IUserService
    {
        Task<IList<UserViewModel>> GetAllAsync();
        Task<UserViewModel?> GetByIdAsync(int id);

        // vraci seznam chyb - prazdny seznam znamena uspech
        Task<IList<string>> UpdateAsync(UserViewModel model);
        Task<bool> DeleteAsync(int id);

        IList<string> GetRoleNames();

        // Id hrace propojeneho s uzivatelem (null = neni propojen)
        Task<int?> GetPlayerIdAsync(string userName);
    }
}
