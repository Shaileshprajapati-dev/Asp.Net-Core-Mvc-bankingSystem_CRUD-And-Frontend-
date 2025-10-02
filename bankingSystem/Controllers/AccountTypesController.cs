using bankingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace bankingSystem.Controllers
{
    [Authorize] // सिर्फ logged-in users ही access कर पाएंगे
    public class AccountTypesController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public AccountTypesController(BankingSystemDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.AccountTypes.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var accountType = await _context.AccountTypes
                .Include(a => a.Accounts)
                .FirstOrDefaultAsync(m => m.AccountTypeId == id);

            if (accountType == null) return NotFound();

            return View(accountType);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TypeCode,TypeName,InterestRate,MinBalance")] AccountType accountType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(accountType);
                await _context.SaveChangesAsync();
                TempData["AlertMessage"] = "Account Type created successfully!";
                TempData["AlertType"] = "success";
                return RedirectToAction(nameof(Index));
            }
            TempData["AlertMessage"] = "Failed to create Account Type!";
            TempData["AlertType"] = "danger";
            return View(accountType);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var accountType = await _context.AccountTypes.FindAsync(id);
            if (accountType == null) return NotFound();

            return View(accountType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AccountTypeId,TypeCode,TypeName,InterestRate,MinBalance")] AccountType accountType)
        {
            if (id != accountType.AccountTypeId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(accountType);
                    await _context.SaveChangesAsync();
                    TempData["AlertMessage"] = "Account Type updated successfully!";
                    TempData["AlertType"] = "success";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountTypeExists(accountType.AccountTypeId))
                    {
                        TempData["AlertMessage"] = "Account Type not found!";
                        TempData["AlertType"] = "danger";
                        return NotFound();
                    }
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            TempData["AlertMessage"] = "Failed to update Account Type!";
            TempData["AlertType"] = "danger";
            return View(accountType);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var accountType = await _context.AccountTypes.FirstOrDefaultAsync(m => m.AccountTypeId == id);
            if (accountType == null) return NotFound();

            return View(accountType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var accountType = await _context.AccountTypes.FindAsync(id);
            if (accountType != null)
            {
                _context.AccountTypes.Remove(accountType);
                await _context.SaveChangesAsync();
                TempData["AlertMessage"] = "Account Type deleted successfully!";
                TempData["AlertType"] = "success";
            }
            else
            {
                TempData["AlertMessage"] = "Failed to delete Account Type!";
                TempData["AlertType"] = "danger";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AccountTypeExists(int id)
        {
            return _context.AccountTypes.Any(e => e.AccountTypeId == id);
        }
    }
}
