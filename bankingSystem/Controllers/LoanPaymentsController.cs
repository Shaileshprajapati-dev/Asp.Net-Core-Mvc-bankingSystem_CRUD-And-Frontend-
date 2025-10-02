using bankingSystem.Data;
using bankingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace bankingSystem.Controllers
{
    public class LoanPaymentsController : Controller
    {
        private readonly BankingSystemDbContext _context;

        public LoanPaymentsController(BankingSystemDbContext context)
        {
            _context = context;
        }

        // GET: LoanPayments
        public async Task<IActionResult> Index()
        {
            var payments = _context.LoanPayments.Include(lp => lp.Loan);
            return View(await payments.ToListAsync());
        }

        // GET: LoanPayments/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var loanPayment = await _context.LoanPayments
                .Include(lp => lp.Loan)
                .FirstOrDefaultAsync(m => m.LoanPaymentId == id);

            if (loanPayment == null) return NotFound();

            return View(loanPayment);
        }

        // GET: LoanPayments/Create
        public IActionResult Create()
        {
            ViewData["LoanId"] = new SelectList(_context.Loans, "LoanId", "LoanType");
            return View();
        }

        // POST: LoanPayments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LoanPaymentId,LoanId,PaymentDate,AmountPaid,PrincipalPart,InterestPart,BalanceAfter,PaymentMode")] LoanPayment loanPayment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loanPayment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Payment recorded successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["LoanId"] = new SelectList(_context.Loans, "LoanId", "LoanType", loanPayment.LoanId);
            return View(loanPayment);
        }

        // GET: LoanPayments/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var loanPayment = await _context.LoanPayments.FindAsync(id);
            if (loanPayment == null) return NotFound();

            ViewData["LoanId"] = new SelectList(_context.Loans, "LoanId", "LoanType", loanPayment.LoanId);
            return View(loanPayment);
        }

        // POST: LoanPayments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("LoanPaymentId,LoanId,PaymentDate,AmountPaid,PrincipalPart,InterestPart,BalanceAfter,PaymentMode")] LoanPayment loanPayment)
        {
            if (id != loanPayment.LoanPaymentId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loanPayment);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Payment updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoanPaymentExists(loanPayment.LoanPaymentId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LoanId"] = new SelectList(_context.Loans, "LoanId", "LoanType", loanPayment.LoanId);
            return View(loanPayment);
        }

        // GET: LoanPayments/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var loanPayment = await _context.LoanPayments
                .Include(lp => lp.Loan)
                .FirstOrDefaultAsync(m => m.LoanPaymentId == id);

            if (loanPayment == null) return NotFound();

            return View(loanPayment);
        }

        // POST: LoanPayments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var loanPayment = await _context.LoanPayments.FindAsync(id);
            if (loanPayment != null)
            {
                _context.LoanPayments.Remove(loanPayment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Payment deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LoanPaymentExists(long id)
        {
            return _context.LoanPayments.Any(e => e.LoanPaymentId == id);
        }
    }
}
