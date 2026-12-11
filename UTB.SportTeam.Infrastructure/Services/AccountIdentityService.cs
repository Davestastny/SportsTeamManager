using Microsoft.AspNetCore.Identity;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Infrastructure.Identity;

namespace UTB.SportTeam.Infrastructure.Services
{
    public class AccountIdentityService : IAccountService
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;

        public AccountIdentityService(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public async Task<bool> LoginAsync(LoginViewModel model)
        {
            SignInResult result = await signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
            return result.Succeeded;
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }

        public async Task<IList<string>> RegisterAsync(RegisterViewModel model)
        {
            User user = new User
            {
                UserName = model.UserName,
                Email = model.Email
            };

            IdentityResult result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                return result.Errors.Select(e => e.Description).ToList();
            }

            // novy uzivatel dostane vzdy roli Hrac, vyssi role prideluje admin
            await userManager.AddToRoleAsync(user, RoleNames.Hrac);
            await signInManager.SignInAsync(user, isPersistent: false);
            return new List<string>();
        }
    }
}
