using CouplesNexus.Models;
using CouplesNexus.Models.ViewModels;
using CouplesNexus.Services; // Подключаем сервис
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CouplesNexus.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService; // Поле для сервиса

        public AccountController(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm, IEmailService emailService)
        {
            _userManager = um;
            _signInManager = sm;
            _emailService = emailService; // Внедряем сервис
        }

        [HttpGet] public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email, Nickname = model.Nickname };

                // Генерируем 4-значный код
                var code = new Random().Next(1000, 9999).ToString();
                user.VerificationCode = code;

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // === ОТПРАВКА РЕАЛЬНОГО ПИСЬМА ===
                    string subject = "🔐 Ваш код подтверждения CouplesNexus";
                    string body = $@"
                        <div style='font-family: Arial, sans-serif; padding: 20px; background-color: #f4f4f4;'>
                            <div style='max-width: 600px; margin: 0 auto; background: white; padding: 20px; border-radius: 10px; box-shadow: 0 2px 5px rgba(0,0,0,0.1);'>
                                <h2 style='color: #6200ea;'>Добро пожаловать, {model.Nickname}!</h2>
                                <p>Спасибо за регистрацию. Для подтверждения аккаунта введите этот код:</p>
                                <div style='background: #f0f2f5; padding: 15px; text-align: center; border-radius: 8px; margin: 20px 0;'>
                                    <span style='font-size: 24px; font-weight: bold; letter-spacing: 5px; color: #333;'>{code}</span>
                                </div>
                                <p style='color: #888; font-size: 12px;'>Если вы не регистрировались, просто удалите это письмо.</p>
                            </div>
                        </div>";

                    try
                    {
                        await _emailService.SendEmailAsync(user.Email, subject, body);
                        TempData["Success"] = "Код подтверждения отправлен на Email!";
                    }
                    catch (Exception ex)
                    {
                        // Если отправка не удалась (например, неверный пароль в appsettings), не крашим приложение
                        ModelState.AddModelError("", "Ошибка отправки письма: " + ex.Message);
                        TempData["DemoCode"] = code; // Резервный вариант (показать код на экране)
                    }

                    return RedirectToAction("VerifyEmail", new { email = user.Email });
                }
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        [HttpGet] public IActionResult VerifyEmail(string email) => View(new VerifyEmailViewModel { Email = email });

        [HttpPost]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null && user.VerificationCode == model.Code)
            {
                user.IsEmailVerified = true;
                user.VerificationCode = null;
                await _userManager.UpdateAsync(user);
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "Неверный код подтверждения");
            return View(model);
        }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    if (user.IsBlocked) { ModelState.AddModelError("", "Аккаунт заблокирован."); return View(model); }
                }
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);
                if (result.Succeeded) return RedirectToAction("Index", "Home");
                ModelState.AddModelError("", "Неверный логин или пароль");
            }
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}