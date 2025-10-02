using bankingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace bankingSystem.Controllers
{
    [Authorize] // सिर्फ logged-in users ही access कर पाएंगे
    public class CardsController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public CardsController(BankingSystemDbContext context)
        {
            _context = context;
        }

        // GET: Cards
        public async Task<IActionResult> Index()
        {
            var cards = _context.Cards.Include(c => c.Account);
            return View(await cards.ToListAsync());
        }

        // GET: Cards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var card = await _context.Cards
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardId == id);

            if (card == null) return NotFound();

            return View(card);
        }

        // GET: Cards/Create
        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber");
            return View();
        }

        // POST: Cards/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CardId,AccountId,CardNumber,CardType,CardHolderName,ExpiryDate,Cvvhash,IsActive,IssuedAt,BlockedAt")] Card card)
        {
            if (ModelState.IsValid)
            {
                card.IssuedAt = DateTime.Now;
                _context.Add(card);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Card created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber", card.AccountId);
            TempData["ErrorMessage"] = "Error occurred while creating card.";
            return View(card);
        }

        // GET: Cards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber", card.AccountId);
            return View(card);
        }

        // POST: Cards/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CardId,AccountId,CardNumber,CardType,CardHolderName,ExpiryDate,Cvvhash,IsActive,IssuedAt,BlockedAt")] Card card)
        {
            if (id != card.CardId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Card updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CardExists(card.CardId))
                        return NotFound();
                    else
                    {
                        TempData["ErrorMessage"] = "Error occurred while updating card.";
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts, "AccountId", "AccountNumber", card.AccountId);
            TempData["ErrorMessage"] = "Validation failed while editing card.";
            return View(card);
        }

        // GET: Cards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var card = await _context.Cards
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardId == id);

            if (card == null) return NotFound();

            return View(card);
        }

        // POST: Cards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card != null)
            {
                _context.Cards.Remove(card);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Card deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Card not found!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CardExists(int id)
        {
            return _context.Cards.Any(c => c.CardId == id);
        }
    }
}
