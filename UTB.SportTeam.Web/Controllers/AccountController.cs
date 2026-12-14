using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;

namespace UTB.SportTeam.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService accountService;
        private readonly ILogger<AccountController> logger;

        public AccountController(IAccountService accountService, ILogger<AccountController> logger)
        {
            this.accountService = accountService;
            this.logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await accountService.LoginAsync(model);
            if (!success)
            {
                logger.LogWarning("Neuspesne prihlaseni uzivatele {UserName}", model.UserName);
                ModelState.AddModelError(string.Empty, "Neplatné uživatelské jméno nebo heslo.");
                return View(model);
            }

            logger.LogInformation("Uzivatel {UserName} se prihlasil", model.UserName);

            // Url.IsLocalUrl - ochrana proti presmerovani na cizi web
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            IList<string> errors = await accountService.RegisterAsync(model);
            if (errors.Count > 0)
            {
                logger.LogWarning("Registrace uzivatele {UserName} selhala: {Errors}", model.UserName, string.Join("; ", errors));
                foreach (string error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                return View(model);
            }

            logger.LogInformation("Zaregistroval se novy uzivatel {UserName}", model.UserName);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            logger.LogInformation("Uzivatel {UserName} se odhlasil", User.Identity?.Name);
            await accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
