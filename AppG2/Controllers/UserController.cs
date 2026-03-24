using Entity;
using Factory;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace AppG2.Controllers
{
    public class UserController : Controller
    {
        fUser factory { get; set; }
       

        public UserController()
        {
            factory = new fUser();
            

        }
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
      

        [AllowAnonymous]
        public ActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
      
        public ActionResult Login(eLogin entity)
        {
            eUser user = factory.forUserName(entity.UserName);
            ViewBag.message = "";
            if (user != null)
            {
                if (user.Password == entity.Password)
                {
                    var Identity = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim("User", user.UserName ?? ""),
                        new Claim("User_Id", user.Id.ToString()),
                        new Claim("User_Name", user.Name ?? ""),
                        new Claim("UserCategory_Id", user.UserCategory?.Id.ToString() ?? "0"),
                        new Claim("UserCategory", user.UserCategory?.Description.ToString()),
                        new Claim("Administrador", user.Administrador.ToString()),

                   }, DefaultAuthenticationTypes.ApplicationCookie);


                    var context = Request.GetOwinContext();
                    var authentication = context.Authentication;
                    authentication.SignIn(Identity);

                    return RedirectToAction("index", "Home");
                }
                else
                {
                    ViewBag.message = "Acceso denegado";
                }

            }
            return View(entity);
        }

        public ActionResult Logout()
        {
            var context = Request.GetOwinContext();
            var authManager = context.Authentication;
            authManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Login", "User");
        }
    }
}