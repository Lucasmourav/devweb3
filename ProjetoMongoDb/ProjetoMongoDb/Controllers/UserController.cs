using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjetoMongoDb.Models;
using System.Text;

namespace ProjetoMongoDb.Controllers
{
    public class UserController : Controller
    {
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<ApplicationRole> _roleManager;
        private UserController(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> RoleManager)
        {
            _userManager = userManager;
            _roleManager = RoleManager;
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (ModelState.IsValid) 
            {
                ApplicationUser appuser = new ApplicationUser();
                //tirar os espacos
                string userName = user.NomeCompleto.Replace("", "");
                //tirar todos os acertos
                var normalizedString = userName.Normalize(System.Text.NormalizationForm.FormD);



                appuser.UserName = "Lucas";
                appuser.Email = user.Email;
                appuser.NomeCompleto = user.NomeCompleto;
                IdentityResult result = await _userManager.CreateAsync(appuser, user.Password);
                if (result.Succeeded)
                {
                    ViewBag.Message = "Usuario Cadastrado com Sucesso";
                }
                else 
                {
                    foreach (IdentityError error in result.Errors) 
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }//if
            return View(user);
        }
    }
}
