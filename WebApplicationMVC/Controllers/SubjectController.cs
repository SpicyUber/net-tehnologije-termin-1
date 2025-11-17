using Microsoft.AspNetCore.Mvc;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class SubjectController : Controller
    {
        public IActionResult Details(int id)
        {
            
            List< SubjectModel > subjects = new List<SubjectModel>();
           subjects.Add( new SubjectModel() {Id=0,Department="OIKT",Katedra="Katedra za IT" });
            subjects.Add(new SubjectModel() { Id = 1, Department = "Projektovanje Softvera", Katedra = "Katedra za SI" });
            subjects.Add(new SubjectModel() { Id = 2, Department = "Modelovanje Poslovnih Procesa", Katedra = "Katedra za IS" });
            foreach (SubjectModel subject in subjects) { if (subject.Id == id) { System.Diagnostics.Debug.WriteLine(id); return View(subject); } }
            return View();
        }
    }
}
