using Microsoft.AspNetCore.Mvc;
using MiniBankCRM.Data;
using System.Linq;

namespace MiniBankCRM.Controllers
{
    public class DashboardController : Controller
    {
        private readonly MiniBankContext _context;

        public DashboardController(MiniBankContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new
            {
                TotalCustomers = _context.Customers.Count(),
                TotalAccounts = _context.Accounts.Count(),
                TotalBalance = _context.Accounts.Sum(a => a.Balance),
                LatestTransactions = _context.Transactions
                    .OrderByDescending(t => t.Date)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}