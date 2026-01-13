using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyCompany.Models;

namespace MyCompany.Controllers
{
    public class AccountController : Controller
    {
        //отвечает только за аут
        //юзер вводит логин -> манагер проверяет и выдает куку -> кука летит в браузер
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager; //di
        }


        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl)
        {
            await _signInManager.SignOutAsync(); //принуждаем выйти перед тем как залогиниться

            //viewbag - для передачи данных между контроллером и представлением
            //запоминаем url куда пользователь хотел пойти перед логином 
            ViewBag.ReturnUrl = returnUrl;

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            //запоминаем url куда пользователь хотел пойти перед логином 
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid) return View(model); //юзер ввел некорректные данные в форме

            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(model.UserName!, model.Password!, model.RememberMe, false);

            if (result.Succeeded) return Redirect(returnUrl ?? "/");

            //else
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
            return View(model);


        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home"); //редирект на HomeConrtoller и Index()
        }
    }
}
