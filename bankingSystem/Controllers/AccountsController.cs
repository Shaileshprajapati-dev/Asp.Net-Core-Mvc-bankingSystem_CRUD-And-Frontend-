using bankingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace bankingSystem.Controllers
{
    [Authorize]
    public class AccountsController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public AccountsController(BankingSystemDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // TODO: Add registration logic here (save user to DB)
                TempData["Success"] = "Registration successful!";
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }
        // GET: Accounts
        public async Task<IActionResult> Index()
        {
            var accounts = await _context.Accounts
                .Include(a => a.Customer)
                .Include(a => a.AccountType)
                .Include(a => a.Branch)
                .ToListAsync();
            return View(accounts);
        }

        // GET: Accounts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var account = await _context.Accounts
                .Include(a => a.Customer)
                .Include(a => a.AccountType)
                .Include(a => a.Branch)
                .Include(a => a.Cards)
                .Include(a => a.Transactions)
                .Include(a => a.FixedDeposits)
                .FirstOrDefaultAsync(a => a.AccountId == id);

            if (account == null)
                return NotFound();

            return View(account);
        }
        // GET: Accounts/OpenAccount
        public IActionResult OpenAccount()
        {
            // Dropdowns for form
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FirstName");
            ViewData["AccountTypeId"] = new SelectList(_context.AccountTypes, "AccountTypeId", "TypeName");
            ViewData["BranchId"] = new SelectList(_context.Branches, "BranchId", "BranchName");
            return View();
        }

        // POST: Accounts/OpenAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OpenAccount(Account account)
        {
            if (ModelState.IsValid)
            {
                account.CreatedAt = DateTime.UtcNow;
                _context.Add(account);
                await _context.SaveChangesAsync();

                // Optional: You can add alert or TempData message
                TempData["SuccessMessage"] = "Account opened successfully!";

                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "FirstName", account.CustomerId);
            ViewData["AccountTypeId"] = new SelectList(_context.AccountTypes, "AccountTypeId", "TypeName", account.AccountTypeId);
            ViewData["BranchId"] = new SelectList(_context.Branches, "BranchId", "BranchName", account.BranchId);
            return View(account);
        }

        // GET: Accounts/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FirstName");
            ViewData["AccountTypeId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.AccountTypes, "AccountTypeId", "TypeName");
            ViewData["BranchId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Branches, "BranchId", "BranchName");
            return View();
        }

        // POST: Accounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Account account)
        {
            if (ModelState.IsValid)
            {
                account.CreatedAt = DateTime.UtcNow;
                _context.Add(account);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FirstName", account.CustomerId);
            ViewData["AccountTypeId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.AccountTypes, "AccountTypeId", "TypeName", account.AccountTypeId);
            ViewData["BranchId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Branches, "BranchId", "BranchName", account.BranchId);
            return View(account);
        }

        // GET: Accounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var account = await _context.Accounts.FindAsync(id);
            if (account == null) return NotFound();

            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FirstName", account.CustomerId);
            ViewData["AccountTypeId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.AccountTypes, "AccountTypeId", "TypeName", account.AccountTypeId);
            ViewData["BranchId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Branches, "BranchId", "BranchName", account.BranchId);
            return View(account);
        }

        // POST: Accounts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Account account)
        {
            if (id != account.AccountId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountExists(account.AccountId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Customers, "CustomerId", "FirstName", account.CustomerId);
            ViewData["AccountTypeId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.AccountTypes, "AccountTypeId", "TypeName", account.AccountTypeId);
            ViewData["BranchId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Branches, "BranchId", "BranchName", account.BranchId);
            return View(account);
        }

        // GET: Accounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var account = await _context.Accounts
                .Include(a => a.Customer)
                .Include(a => a.AccountType)
                .Include(a => a.Branch)
                .FirstOrDefaultAsync(a => a.AccountId == id);

            if (account == null) return NotFound();

            return View(account);
        }

        // POST: Accounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account != null)
            {
                _context.Accounts.Remove(account);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AccountExists(int id)
        {
            return _context.Accounts.Any(e => e.AccountId == id);
        }
    }
}
