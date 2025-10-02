using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using bankingSystem.Models;

namespace bankingSystem.Controllers
{
    [Authorize] // सिर्फ login users access कर पाएंगे
    public class TransactionsController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public TransactionsController(BankingSystemDbContext context)
        {
            _context = context;
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var transactions = _context.Transactions
                                       .Include(t => t.Account)
                                       .OrderByDescending(t => t.CreatedAt);
            return View(await transactions.ToListAsync());
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(m => m.TransactionId == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // GET: Transactions/Create
        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber");
            return View();
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransactionRef,AccountId,TransactionType,Amount,BalanceAfter,RelatedAccountId,Channel,Remarks")] Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                transaction.CreatedAt = DateTime.UtcNow;
                // फिलहाल user id को null रखा है, आप चाहें तो identity से ले सकते हैं
                transaction.CreatedBy = null;

                _context.Add(transaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber", transaction.AccountId);
            return View(transaction);
        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return NotFound();

            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber", transaction.AccountId);
            return View(transaction);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("TransactionId,TransactionRef,AccountId,TransactionType,Amount,BalanceAfter,RelatedAccountId,Channel,Remarks")] Transaction transaction)
        {
            if (id != transaction.TransactionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // पुराना data ले आओ ताकि CreatedAt/CreatedBy overwrite ना हो
                    var existingTransaction = await _context.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.TransactionId == id);
                    if (existingTransaction == null) return NotFound();

                    transaction.CreatedAt = existingTransaction.CreatedAt;
                    transaction.CreatedBy = existingTransaction.CreatedBy;

                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionExists(transaction.TransactionId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber", transaction.AccountId);
            return View(transaction);
        }

        // GET: Transactions/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(m => m.TransactionId == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(long id)
        {
            return _context.Transactions.Any(e => e.TransactionId == id);
        }
    }
}
