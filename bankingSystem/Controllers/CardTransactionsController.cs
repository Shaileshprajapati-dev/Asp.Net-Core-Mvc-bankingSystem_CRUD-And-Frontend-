using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using bankingSystem.Models;

namespace bankingSystem.Controllers
{
    public class CardTransactionsController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public CardTransactionsController(BankingSystemDbContext context)
        {
            _context = context;
        }
         public async Task<IActionResult> Index() { var transactions = _context.CardTransactions.Include(ct => ct.Card); return View(await transactions.ToListAsync()); }
        // GET: CardTransactions/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.CardTransactions
                .Include(ct => ct.Card)
                .FirstOrDefaultAsync(ct => ct.CardTransactionId == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // GET: CardTransactions/Create
        public IActionResult Create()
        {
            ViewData["CardId"] = new SelectList(_context.Cards, "CardId", "CardNumber");
            return View();
        }

        // POST: CardTransactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CardTransactionId,CardId,TransactionRef,Amount,MerchantName,MerchantCategory,TransactionDate,Status")] CardTransaction transaction)
        {
            if (ModelState.IsValid)
            {
                transaction.TransactionDate = DateTime.Now;
                _context.Add(transaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = transaction.CardTransactionId });
            }
            ViewData["CardId"] = new SelectList(_context.Cards, "CardId", "CardNumber", transaction.CardId);
            return View(transaction);
        }

        // GET: CardTransactions/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.CardTransactions.FindAsync(id);
            if (transaction == null) return NotFound();

            ViewData["CardId"] = new SelectList(_context.Cards, "CardId", "CardNumber", transaction.CardId);
            return View(transaction);
        }

        // POST: CardTransactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("CardTransactionId,CardId,TransactionRef,Amount,MerchantName,MerchantCategory,TransactionDate,Status")] CardTransaction transaction)
        {
            if (id != transaction.CardTransactionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Details), new { id = transaction.CardTransactionId });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.CardTransactions.Any(e => e.CardTransactionId == transaction.CardTransactionId))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["CardId"] = new SelectList(_context.Cards, "CardId", "CardNumber", transaction.CardId);
            return View(transaction);
        }

        // GET: CardTransactions/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var transaction = await _context.CardTransactions
                .Include(ct => ct.Card)
                .FirstOrDefaultAsync(ct => ct.CardTransactionId == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // POST: CardTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var transaction = await _context.CardTransactions.FindAsync(id);
            if (transaction != null)
            {
                _context.CardTransactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Create"); // या Index अगर बाद में चाहो
        }
    }
}
