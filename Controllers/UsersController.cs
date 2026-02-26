using System.Threading.Tasks;
using LapShop;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MyApp.Namespace
{
    public class UsersController : Controller
    {
        UserManager<ApplicationUser> _UserManager;
        SignInManager<ApplicationUser> _SignInManager;
        public UsersController(UserManager<ApplicationUser> userManager
        , SignInManager<ApplicationUser> signInManager)
        {
            _UserManager = userManager;
            _SignInManager = signInManager;
        }
        // GET: UsersController
        public ActionResult Login(string returnUrl)
        {
            UserModel User = new UserModel()
            {
                ReturnUrl = returnUrl
            };
            return View(User);
        }
        public async Task<ActionResult> Logout()
        {
            await _SignInManager.SignOutAsync();
            return Redirect("~/");
        }

        public ActionResult Register()
        {
            return View(new UserModel());
        }
        [HttpPost]
        public async Task<ActionResult> Register(UserModel userModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", userModel);
            }
            ApplicationUser User = new ApplicationUser()
            {
                FirstName = userModel.FirstName,
                LastName = userModel.LastName,
                Email = userModel.Email,
                UserName = userModel.Email
            };
            try
            {
                var Result = await _UserManager.CreateAsync(User, userModel.Password);
                if (Result.Succeeded)
                {
                    var loginResult = await
                     _SignInManager.
                     PasswordSignInAsync(User.Email, userModel.Password, true, true);
                     var UserRoles = await _UserManager.FindByEmailAsync(User.Email);

                     await _UserManager.AddToRoleAsync(UserRoles,"Customer");
                     
                    if (loginResult.Succeeded)
                    {
                        return Redirect("/Order/OrderSuccess");
                    }
                    else
                    {

                    }
                }
                else
                {

                }

            }
            catch (Exception ex)
            {

            }
            return View(new UserModel());
        }


        [HttpPost]
        public async Task<ActionResult> Login(UserModel userModel)
        {
            // if (!ModelState.IsValid)
            // {
            //     return View("Register", userModel);
            // }

            try
            {
                var loginResult = await _SignInManager.PasswordSignInAsync
                (userModel.Email, userModel.Password, true, true);
                if (loginResult.Succeeded)
                {
                    if (string.IsNullOrEmpty(userModel.ReturnUrl))
                    {
                        return Redirect("~/");
                    }
                    else
                    {
                        return Redirect(userModel.ReturnUrl);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "login Error");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Email أو Password غير صحيح");
            }

            return View(userModel);
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}
