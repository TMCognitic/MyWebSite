using Microsoft.AspNetCore.Mvc;
using MyWebSite.Bll.Entities;
using MyWebSite.Bll.Repositories;
using MyWebSite.Models.Forms;


namespace MyWebSite.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentRepository _studentRepository;

        public HomeController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public IActionResult Index()
        {
        
            return View(_studentRepository.Get());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateStudentForm form)
        {
            if(!ModelState.IsValid)
            {
                return View(form);
            }

            _studentRepository.Insert(new Student(form.LastName, form.FirstName, form.YearResult, form.SectionId));
            return RedirectToAction("Index");
        }
    }
}
