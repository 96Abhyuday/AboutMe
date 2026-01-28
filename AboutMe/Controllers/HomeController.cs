using AboutMe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace AboutMe.Controllers
{
    public class HomeController : Controller
    {
        PortfolioEntities db = new PortfolioEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }
        public ActionResult Projects()
        {
            return View(db.projects.ToList());
        }
        public ActionResult Skill()
        {
            SkillViewModel rm = new SkillViewModel();
            rm.Frontendskills = db.frontends.ToList();
            rm.Backendskills = db.backends.ToList();
            rm.DevelopmentTools = db.Developments.ToList();
            rm.Professionalskill = db.Professionals.ToList();
            
            return View(rm);
        }

        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact(Contact cd)
        {
            //ViewBag.Message = "Your contact page.";
            try
            {

                db.Contacts.Add(cd);
                db.SaveChanges();
                Response.Write("<script>alert('Thank you for contacting us. We will get back to you shortly.');</script>");
                return View();
            }
            catch (Exception)
            {
                Response.Write("<script>alert('Error occurred while submitting your message. Please try again later.');</script>");
                return View();
            }
        }
        public ActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AdminLogin(string email, String password)
        {
            if(email == "Admin@gmail.com" && password == "Admin@123")
            {
                Session["adminName"] = email;
                return RedirectToAction("AdminIndex", "Admin");
            }
            else
            {
                Response.Write("<script>alert('Username Or Password is Incorrect'),window.location.href='/Home/AdminLogin'</script>");
            }
            return View();
        }
    }
}