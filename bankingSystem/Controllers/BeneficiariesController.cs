using bankingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace bankingSystem.Controllers
{
    [Authorize] // सिर्फ logged-in users ही access कर पाएंगे
    public class BeneficiariesController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public BeneficiariesController(BankingSystemDbContext context)
        {
            _context = context;
        }

        // GET: Beneficiaries
        public async Task<IActionResult> Index()
        {
            var beneficiaries = _context.Beneficiaries.Include(b => b.Customer);
            return View(await beneficiaries.ToListAsync());
        }


        // GET: Beneficiaries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var beneficiary = await _context.Beneficiaries
                .Include(b => b.Customer)
                .FirstOrDefaultAsync(m => m.BeneficiaryId == id);

            if (beneficiary == null)
                return NotFound();

            return View(beneficiary);
        }

        // GET: Beneficiaries/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FullName");
            return View();
        }

        // POST: Beneficiaries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BeneficiaryId,CustomerId,BeneficiaryName,BeneficiaryAccountNumber,BeneficiaryIfsc,BankName,Nickname,IsVerified,CreatedAt")] Beneficiary beneficiary)
        {
            if (ModelState.IsValid)
            {
                beneficiary.CreatedAt = DateTime.Now;
                _context.Add(beneficiary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FullName", beneficiary.CustomerId);
            return View(beneficiary);
        }

        // GET: Beneficiaries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary == null)
                return NotFound();

            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FullName", beneficiary.CustomerId);
            return View(beneficiary);
        }

        // POST: Beneficiaries/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BeneficiaryId,CustomerId,BeneficiaryName,BeneficiaryAccountNumber,BeneficiaryIfsc,BankName,Nickname,IsVerified,CreatedAt")] Beneficiary beneficiary)
        {
            if (id != beneficiary.BeneficiaryId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(beneficiary);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BeneficiaryExists(beneficiary.BeneficiaryId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FullName", beneficiary.CustomerId);
            return View(beneficiary);
        }

        // GET: Beneficiaries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var beneficiary = await _context.Beneficiaries
                .Include(b => b.Customer)
                .FirstOrDefaultAsync(m => m.BeneficiaryId == id);

            if (beneficiary == null)
                return NotFound();

            return View(beneficiary);
        }

        // POST: Beneficiaries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            _context.Beneficiaries.Remove(beneficiary);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BeneficiaryExists(int id)
        {
            return _context.Beneficiaries.Any(e => e.BeneficiaryId == id);
        }
    }
}
