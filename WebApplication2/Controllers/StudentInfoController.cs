using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class StudentInfoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(StudentInfo studentInfo)
        {
           

            //if(studentInfo.Email == "divyesh@weltec.com")
            //{
            //    ModelState.AddModelError("email", "email already exist");

            //}

            if (!ModelState.IsValid)
            {
                return View(studentInfo);
            }

            return View();
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            // Check model validation first (Required fields)
            if (!ModelState.IsValid)
            {
              
                return View(model);
            }

            // Hardcoded credentials
            if (model.Email != "admin@weltec.com" || model.Password != "test123")
            {
                ModelState.AddModelError(string.Empty, "Username and Password is invalid");
                return View(model);
            }

            // Success (redirect anywhere)
            return RedirectToAction("Index", "Home");
        }


        public JsonResult IsEmailAvailable(string email)
        {
            

            if (email == "divyesh@weltec.in")
            {
                return Json("Email already exists");
            }

            return Json(true);
        }

    }
}
