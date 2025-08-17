using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniBankCRM.Data;
using MiniBankCRM.Models;

namespace MiniBankCRM.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly MiniBankContext _context;

        public TransactionsController(MiniBankContext context)
        {
            _context = context;
        }

        // GET: Transactions
        public async Task<IActionResult> Index()
        {
            var miniBankContext = _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Customer);   // ✅ load customer too

            return View(await miniBankContext.ToListAsync());
        }

        // GET: Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Customer)   // ✅ include customer
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // GET: Transactions/Create
        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(
                _context.Accounts.Include(a => a.Customer).ToList(),
                "Id",
                "Customer.FullName"
            );

            return View();
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Date,Amount,Type,AccountId")] Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                // Add the transaction
                _context.Add(transaction);

                // Find the related account
                var account = await _context.Accounts.FindAsync(transaction.AccountId);
                if (account != null)
                {
                    if (transaction.Type == "Deposit" || transaction.Type == "Salary")
                    {
                        account.Balance += transaction.Amount;
                    }
                    else if (transaction.Type == "Withdrawal" || transaction.Type == "Loan Payment")
                    {
                        account.Balance -= transaction.Amount;
                    }
                    else if (transaction.Type == "Transfer")
                    {
                        account.Balance -= transaction.Amount;
                        // 🔹 could extend later to credit another account
                    }

                    _context.Update(account);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["AccountId"] = new SelectList(
                _context.Accounts.Include(a => a.Customer).ToList(),
                "Id",
                "Customer.FullName",
                transaction.AccountId
            );

            return View(transaction);
        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            ViewData["AccountId"] = new SelectList(
                _context.Accounts.Include(a => a.Customer).ToList(),
                "Id",
                "Customer.FullName",
                transaction.AccountId
            );

            return View(transaction);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Amount,Type,AccountId")] Transaction transaction)
        {
            if (id != transaction.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionExists(transaction.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["AccountId"] = new SelectList(
                _context.Accounts.Include(a => a.Customer).ToList(),
                "Id",
                "Customer.FullName",
                transaction.AccountId
            );

            return View(transaction);
        }

        // GET: Transactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Customer)   // ✅ include customer
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }
    }
}