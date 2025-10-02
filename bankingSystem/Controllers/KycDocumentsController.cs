using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using bankingSystem.Models;

namespace bankingSystem.Controllers
{
    public class KycDocumentsController : Controller
    {
        private readonly BankingSystemDbContext _context;
        private readonly IWebHostEnvironment _env;

        public KycDocumentsController(BankingSystemDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: KycDocuments
        public async Task<IActionResult> Index()
        {
            var docs = _context.KycDocuments.Include(k => k.Customer).Include(k => k.VerifiedByNavigation);
            return View(await docs.ToListAsync());
        }

        // GET: KycDocuments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: KycDocuments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KycDocument model, IFormFile DocumentFile)
        {
            if (ModelState.IsValid)
            {
                if (DocumentFile != null && DocumentFile.Length > 0)
                {
                    // Save file in wwwroot/docs folder
                    string uploadFolder = Path.Combine(_env.WebRootPath, "docs");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + DocumentFile.FileName;
                    string filePath = Path.Combine(uploadFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await DocumentFile.CopyToAsync(fileStream);
                    }

                    // Save relative path in DB
                    model.DocumentFilePath = "/docs/" + uniqueFileName;
                }

                model.CreatedAt = DateTime.Now;
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: /KycDocuments/Download/5
        public async Task<IActionResult> Download(int id)
        {
            var doc = await _context.KycDocuments.FindAsync(id);
            if (doc == null || string.IsNullOrEmpty(doc.DocumentFilePath))
                return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, doc.DocumentFilePath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/octet-stream";
            return PhysicalFile(filePath, contentType, Path.GetFileName(filePath));
        }
    }
}
