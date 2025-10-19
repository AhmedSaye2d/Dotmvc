using Dotmvc.Models;
using Dotmvc.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Threading.Tasks;

namespace Dotmvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> manager;
        private readonly SignInManager<ApplicationUser> signIn;

        public AccountController(UserManager<ApplicationUser> manager,SignInManager<ApplicationUser> signIn)
        {
            this.manager = manager;
            this.signIn = signIn;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveRgister(RegisterViewModel registerView)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser();
                user.UserName = registerView.UserName;
                user.PasswordHash = registerView.Password;
               IdentityResult result=await manager.CreateAsync(user,registerView.Password);
                if (result.Succeeded)
                {
                    await signIn.SignInAsync(user,false);
                    return RedirectToAction("Index", "Department");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return View("Register",registerView);
        }
        public async Task<IActionResult> SignOut()
        {
           await signIn.SignOutAsync();
            return View("Login");
        }
        public IActionResult Login()
        {
            return View("Login");
        }
        public async Task<IActionResult> SaveLogin(LoginUser loginUser)
        {
            if (ModelState.IsValid)
            {
              ApplicationUser Appuser=  await manager.FindByNameAsync(loginUser.Name);
                if (Appuser != null)
                {
                   bool found=await  manager.CheckPasswordAsync(Appuser, loginUser.Password);
                    if (found == true)
                    {
                        await signIn.SignInAsync(Appuser, loginUser.Rememberme);
                        return RedirectToAction("Index", "Department");
                    }
                }
                ModelState.AddModelError("", "Username OR Pasword Woring");
            }
            return View("Lodin",loginUser);
        }
    }

}
