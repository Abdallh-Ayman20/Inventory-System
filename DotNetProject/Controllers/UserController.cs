using BL;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace DotNetProject.Controllers
{
    public class UserController : Controller
    {
        IUser clsUser;
        public UserController(IUser user)
        {
            clsUser = user;
        }
        public ActionResult Index()
        {
            var users = clsUser.GetAll();
            return View(users);
        }
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var user = clsUser.Delete(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user)
        {
            //Server side validation
            var existUser = clsUser.CheckExist(user.Email);
            if (existUser!=null)
            {
                ModelState.AddModelError("Email", "Email alread exist");
                return View("Register", user);
            }
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "All Fields required");
                return View("Register", user);
            }
            var add = clsUser.Register(user);
            return RedirectToAction("Login");
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User user)
        {
            ModelState.Remove("FirstName");
            ModelState.Remove("LastName");
            ModelState.Remove("ConfirmPassword");
            var userExist = clsUser.CheckExist(user.Email);
            if (userExist==null)
            {
                ModelState.AddModelError("Email", "Email not Registered");
                return View("Login", user);
            }
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "All Fields required");
                return View("Login", user);
            }
            var register=clsUser.Login(user);
            if (!register)
            {
                ModelState.AddModelError("Password", "Password not Match");
                return View("Login", user);
            }
            HttpContext.Session.SetString("FullName", $"{userExist.FirstName} {userExist.LastName}");
            HttpContext.Session.SetInt32("UserId",userExist.UserId);
            return RedirectToAction("Index", "Product");
        }
        //[HttpPost]
        public ActionResult Logout(int id)
        {
            var user=clsUser.Logout(id);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
