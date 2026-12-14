using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Infrastructure.Identity;

namespace UTB.SportTeam.Infrastructure.Services
{
    public class UserIdentityService : IUserService
    {
        private readonly UserManager<User> userManager;
        private readonly RoleManager<Role> roleManager;

        public UserIdentityService(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public async Task<IList<UserViewModel>> GetAllAsync()
        {
            List<User> users = await userManager.Users.Include(u => u.Player)
                                                      .OrderBy(u => u.UserName)
                                                      .ToListAsync();

            List<UserViewModel> result = new List<UserViewModel>();
            foreach (User user in users)
            {
                result.Add(await ToViewModelAsync(user));
            }
            return result;
        }

        public async Task<UserViewModel?> GetByIdAsync(int id)
        {
            User? user = await userManager.Users.Include(u => u.Player)
                                                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
            {
                return null;
            }
            return await ToViewModelAsync(user);
        }

        public async Task<IList<string>> UpdateAsync(UserViewModel model)
        {
            User? user = await userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
            {
                return new List<string> { "Uživatel neexistuje." };
            }

            // meni se jen tyto udaje - PasswordHash zustava beze zmeny
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.PlayerId = model.PlayerId;

            IdentityResult result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return result.Errors.Select(e => e.Description).ToList();
            }

            // zmena role - odebereme stare a pridame vybranou
            IList<string> currentRoles = await userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(model.Role))
            {
                await userManager.RemoveFromRolesAsync(user, currentRoles);
                await userManager.AddToRoleAsync(user, model.Role);
            }

            return new List<string>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            User? user = await userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return false;
            }

            IdentityResult result = await userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        public IList<string> GetRoleNames()
        {
            return roleManager.Roles.Select(r => r.Name!).OrderBy(n => n).ToList();
        }

        public async Task<int?> GetPlayerIdAsync(string userName)
        {
            User? user = await userManager.FindByNameAsync(userName);
            return user?.PlayerId;
        }

        private async Task<UserViewModel> ToViewModelAsync(User user)
        {
            IList<string> roles = await userManager.GetRolesAsync(user);
            return new UserViewModel
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                Role = roles.FirstOrDefault() ?? string.Empty,
                PlayerId = user.PlayerId,
                PlayerName = user.Player?.FullName
            };
        }
    }
}
