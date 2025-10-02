using bankingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace bankingSystem.Controllers
{
    public class FixedDepositsController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public FixedDepositsController(BankingSystemDbContext context)
        {
            _context = context;
        }

        // GET: FixedDeposits
        public async Task<IActionResult> Index()
        {
            var deposits = await _context.FixedDeposits
                .Include(f => f.Account)
                .ToListAsync();
            return View(deposits);
        }

        // GET: FixedDeposits/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var deposit = await _context.FixedDeposits
                .Include(f => f.Account)
                .FirstOrDefaultAsync(m => m.Fdid == id);

            if (deposit == null) return NotFound();

            return View(deposit);
        }

        // GET: FixedDeposits/Create
        public IActionResult Create()
        {
            ViewBag.AccountId = new SelectList(_context.Accounts, "AccountId", "AccountNumber");
            return View();
        }

        // POST: FixedDeposits/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FixedDeposit deposit)
        {
            if (ModelState.IsValid)
            {
                deposit.Status = "Active";
                deposit.CreatedAt = DateTime.Now;

                _context.FixedDeposits.Add(deposit);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Fixed Deposit created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AccountId = new SelectList(_context.Accounts, "AccountId", "AccountNumber", deposit.AccountId);
            return View(deposit);
        }

        // GET: FixedDeposits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var deposit = await _context.FixedDeposits.FindAsync(id);
            if (deposit == null) return NotFound();

            ViewBag.AccountId = new SelectList(_context.Accounts, "AccountId", "AccountNumber", deposit.AccountId);
            return View(deposit);
        }

        // POST: FixedDeposits/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FixedDeposit deposit)
        {
            if (id != deposit.Fdid) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(deposit);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Fixed Deposit updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FixedDepositExists(deposit.Fdid)) return NotFound();
                    throw;
                }
            }

            ViewBag.AccountId = new SelectList(_context.Accounts, "AccountId", "AccountNumber", deposit.AccountId);
            return View(deposit);
        }

        // GET: FixedDeposits/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var deposit = await _context.FixedDeposits
                .Include(f => f.Account)
                .FirstOrDefaultAsync(m => m.Fdid == id);

            if (deposit == null) return NotFound();

            return View(deposit);
        }

        // POST: FixedDeposits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deposit = await _context.FixedDeposits.FindAsync(id);
            if (deposit != null)
            {
                _context.FixedDeposits.Remove(deposit);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fixed Deposit deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FixedDepositExists(int id)
        {
            return _context.FixedDeposits.Any(e => e.Fdid == id);
        }
    }
}
