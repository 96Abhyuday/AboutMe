
using AboutMe.Filters;
using AboutMe.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common.CommandTrees;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

[AdminAuth]
public class AdminController : Controller
{
    PortfolioEntities db = new PortfolioEntities();

    public ActionResult AdminIndex()
    {
        return View(db.Contacts.ToList());
    }

    public ActionResult Project()
    {
        ViewBag.frontend = db.frontends.ToList();
        ViewBag.backend = db.backends.ToList();
        return View();
    }
    [HttpPost]
    public ActionResult Project(project fg)
    {
        try
        {
            // Image upload
            var file = Request.Files["Image"];
            if (file != null && file.ContentLength > 0)
            {
                string filename = Path.GetFileName(file.FileName);
                file.SaveAs(Server.MapPath("~/Content/Image/" + filename));
                fg.Image = filename;
            }

            // Checkbox data
            string[] backend = Request.Form.GetValues("BackendSkills");
            string[] frontend = Request.Form.GetValues("FrontendSkills");

            fg.BackendSkills = backend != null ? string.Join(",", backend) : "";
            fg.FrontendSkills = frontend != null ? string.Join(",", frontend) : "";
            db.projects.Add(fg);
            db.SaveChanges();
            return RedirectToAction("Projects", "Home");
        }
        catch (Exception ex)
        {
            var msg = ex.InnerException != null
    ? ex.InnerException.InnerException != null
        ? ex.InnerException.InnerException.Message
        : ex.InnerException.Message
    : ex.Message;

            return Content(msg);
        }

    }

    public ActionResult ProjectList()
    {
        if (Session["AdminName"] == null)
        {
            Response.Write("<script>alert('Please Login First');window.location.href='/Home/AdminLogin'</script>");
        }
        return View(db.projects.ToList());
    }
    public ActionResult Frontendskill()
    {
        return View(db.frontends.ToList());
    }
    [HttpPost]
    public ActionResult Frontendskill(frontend row)
    {
        if (Session["AdminName"] != null)
        {
            try
            {

                db.frontends.Add(row);
                db.SaveChanges();
                Response.Write("<script>alert('Frontendskill Added Successfully')</script>");
            }
            catch (Exception)
            {
                Response.Write("<script>alert('Failed Frontendskill Addition')</script>");
            }
            return RedirectToAction("Frontendskill");
        }

        return RedirectToAction("AdminLogin", "Home");
    }
    public ActionResult Backendskill()
    {
        return View(db.backends.ToList());
    }
    [HttpPost]
    public ActionResult Backendskill(backend row)
    {
        try
        {
            db.backends.Add(row);
            db.SaveChanges();
            Response.Write("<script>alert('Backend Skill Added Successfully')</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed Backend Skill Addition')</script>");
        }
        return RedirectToAction("Backendskill");
    }
    public ActionResult DevelopmentTool()
    {
        return View(db.Developments.ToList());
    }
    [HttpPost]
    public ActionResult DevelopmentTool(Development row)
    {
        try
        {
            db.Developments.Add(row);
            db.SaveChanges();
            Response.Write("<script>alert('Development Tool Added Successfully')</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed Development Tool Addition')</script>");
        }
        return RedirectToAction("DevelopmentTool");
    }
    public ActionResult Professionalskill()
    {
        return View(db.Professionals.ToList());
    }
    [HttpPost]
    public ActionResult Professionalskill(Professional row)
    {
        try
        {
            db.Professionals.Add(row);
            db.SaveChanges();
            Response.Write("<script>alert('Professional Skil Added Successfully')</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed Professional Skil Addition')</script>");
        }
        return RedirectToAction("Professionalskill");
    }
    public void Delete(int id)
    {
        try
        {
            frontend fg = db.frontends.SingleOrDefault(x => x.Id == id);
            db.frontends.Remove(fg);
            db.SaveChanges();
            Response.Write("<script>alert('Successfully Deleted Frontend Skill');window.location.href='/Admin/Frontendskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed to Delete Frontend Skill');window.location.href='/Admin/Frontendskill'</script>");
        }
    }
    public void Deleteback(int id)
    {
        try
        {
            backend fg = db.backends.SingleOrDefault(x => x.Id == id);
            db.backends.Remove(fg);
            db.SaveChanges();
            Response.Write("<script>alert('Successfully Deleted Backend Skill');window.location.href='/Admin/Backendskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed to Delete Backend Skill');window.location.href='/Admin/Backendskill'</script>");
        }
    }
    public void Deletedevel(int id)
    {
        try
        {
            Development fg = db.Developments.SingleOrDefault(x => x.Id == id);
            db.Developments.Remove(fg);
            db.SaveChanges();
            Response.Write("<script>alert('Successfully Deleted Development Tools');window.location.href='/Admin/DevelopmentTool'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed to Delete Development Tools');window.location.href='/Admin/DevelopmentTool'</script>");
        }
    }
    public void Deleteprof(int id)
    {
        try
        {
            Professional fg = db.Professionals.SingleOrDefault(x => x.Id == id);
            db.Professionals.Remove(fg);
            db.SaveChanges();
            Response.Write("<script>alert('Successfully Deleted Professional Skill');window.location.href='/Admin/Professionalskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed to Delete Professional Skill');window.location.href='/Admin/Professionalskill'</script>");
        }
    }
    public void Deletecon(int id)
    {
        try
        {
            Contact fg = db.Contacts.SingleOrDefault(x => x.id == id);
            db.Contacts.Remove(fg);
            db.SaveChanges();
            Response.Write("<script>alert('Successfully Deleted Contact');window.location.href='/Admin/AdminIndex'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed to Delete Contact');window.location.href='/Admin/AdminIndex'</script>");
        }
    }
    public void DeleteProj(int id)
    {
        try
        {
            project fg = db.projects.SingleOrDefault(x => x.ProId == id);
            db.projects.Remove(fg);
            db.SaveChanges();
            Response.Write("<script>alert('Successfully Deleted Frontend Skill');window.location.href='/Admin/Frontendskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Failed to Delete Frontend Skill');window.location.href='/Admin/Frontendskill'</script>");
        }
    }
    public ActionResult Update(int Id)
    {
        project model = db.projects.SingleOrDefault(x => x.ProId == Id);
        return View(model);
    }

    [HttpPost]
    public ActionResult Update(project model)
    {
        try
        {
            project up = db.projects.SingleOrDefault(x => x.ProId == model.ProId);
            HttpPostedFileBase file = Request.Files["Image"];
            if (file != null)
            {
                up.Image = file.FileName;
                file.SaveAs(Server.MapPath("~/Content/Image/" + up.Image));
                up.ProName = model.ProName;
                up.ProDesc = model.ProDesc;
                db.SaveChanges();
                Response.Write("<script>alert('Update Successful');window.location.href='/admin/ProjectList'</script>");
            }
            else
            {
                up.Image = null;
            }

        }
        catch (Exception)
        {
            Response.Write("<script>alert('Update Unsuccessful');window.location.href='/admin/Update'</script>");
        }
        return View(model);
    }
    public ActionResult UpdateProf(int Id)
    {
        Professional model = db.Professionals.SingleOrDefault(x => x.Id == Id);
        return View(model);
    }
    [HttpPost]
    public ActionResult UpdateProf(Professional model)
    {
        try
        {
            Professional up = db.Professionals.SingleOrDefault(x => x.Id == model.Id);
            if (up == null)
            {
                Response.Write("<script>alert('Record Not Found');</script>");
                return View(model);
            }
            up.SName = model.SName;
            up.IName = model.IName;
            db.SaveChanges();
            Response.Write("<script>alert('Update Successful');window.location.href='/admin/Professionalskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Update Unsuccessful');window.location.href='/admin/UpdateProf'</script>");
        }
        return View(model);
    }
    public ActionResult UpdateDevel(int Id)
    {
        Development model = db.Developments.SingleOrDefault(x => x.Id == Id);
        return View(model);
    }
    [HttpPost]
    public ActionResult UpdateDevel(Development model)
    {
        try
        {
            Development up = db.Developments.SingleOrDefault(x => x.Id == model.Id);
            up.SName = model.SName;
            up.IName = model.IName;
            db.SaveChanges();
            Response.Write("<script>alert('Update Successful');window.location.href='/admin/UpdateDevelTool'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Update Unsuccessful');window.location.href='/admin/UpdateDevel'</script>");
        }
        return View(model);
    }
    public ActionResult UpdateFront(int Id)
    {
        frontend model = db.frontends.SingleOrDefault(x => x.Id == Id);
        return View(model);
    }
    [HttpPost]
    public ActionResult UpdateFront(frontend model)
    {
        try
        {
            frontend up = db.frontends.SingleOrDefault(x => x.Id == model.Id);
            up.SName = model.SName;
            up.IName = model.IName;
            db.SaveChanges();
            Response.Write("<script>alert('Update Successful');window.location.href='/admin/Frontendskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Update Unsuccessful');window.location.href='/admin/UpdateFront'</script>");
        }
        return View(model);
    }
    public ActionResult UpdateBack(int Id)
    {
        backend model = db.backends.SingleOrDefault(x => x.Id == Id);
        return View(model);
    }
    [HttpPost]
    public ActionResult UpdateBack(backend model)
    {
        try
        {
            backend up = db.backends.SingleOrDefault(x => x.Id == model.Id);
            up.SName = model.SName;
            up.IName = model.IName;
            db.SaveChanges();
            Response.Write("<script>alert('Update Successful');window.location.href='/admin/Backendskill'</script>");
        }
        catch (Exception)
        {
            Response.Write("<script>alert('Update Unsuccessful');window.location.href='/admin/UpdateBack'</script>");
        }
        return View(model);
    }
    [HttpGet]
    public ActionResult Logout()
    {
        Session.Clear();
        return RedirectToAction("AdminLogin", "Home");
    }
}