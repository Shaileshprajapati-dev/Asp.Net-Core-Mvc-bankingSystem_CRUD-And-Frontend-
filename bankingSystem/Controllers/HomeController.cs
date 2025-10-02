using Microsoft.AspNetCore.Mvc;
using bankingSystem.Data;
using bankingSystem.Models;

namespace bankingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly BankingDbContext _context;

        // ✅ Only one constructor
        public HomeController(BankingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactForm model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactForms.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Your message has been sent successfully!";
                return RedirectToAction("Contact");
            }

            return View(model);
        }
    }
}
