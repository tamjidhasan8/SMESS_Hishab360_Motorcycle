/* Automatic Genareted Controller by Istiak AI */
using System.Linq;
using System.Threading.Tasks;
using Hishab360.DAL.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;

namespace Hishab360.Web.Controllers
{
    public class JournalEntriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public JournalEntriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.JournalEntries
				.Include(t => t.FinancialAccount)
                .Include(t => t.FinancialAccount1).OrderByDescending(t=>t.id).ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JournalEntries_Entity JournalEntries)
        {
            if (ModelState.IsValid)
            {
                ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
                JournalEntries.debit_amount = JournalEntries.credit_amount;
                

                //update account balance
                var debitData = _context.FinancialAccount.FirstOrDefault(f => f.id == JournalEntries.debit_account_id);
                var creditData = _context.FinancialAccount.FirstOrDefault(f => f.id == JournalEntries.credit_account_id);

                if ((debitData.account_type== "Asset") && (creditData.account_type == "Asset"))
                {
                    debitData.balance += JournalEntries.debit_amount;
                    creditData.balance -= JournalEntries.credit_amount;
                    JournalEntries.credit_amount = -JournalEntries.credit_amount;
                }
                else if ((debitData.account_type == "Liability") && (creditData.account_type == "Asset"))
                {
                    debitData.balance -= JournalEntries.debit_amount;
                    creditData.balance -= JournalEntries.credit_amount;
                    JournalEntries.debit_amount = -JournalEntries.debit_amount;
                    JournalEntries.credit_amount = -JournalEntries.credit_amount;
                }
                else if ((debitData.account_type == "Expense") && (creditData.account_type == "Asset"))
                {
                    debitData.balance -= JournalEntries.debit_amount;
                    creditData.balance -= JournalEntries.credit_amount;
                    JournalEntries.debit_amount = -JournalEntries.debit_amount;
                    JournalEntries.credit_amount = -JournalEntries.credit_amount;
                }
                else
                {
                    debitData.balance += JournalEntries.debit_amount;
                    creditData.balance += JournalEntries.credit_amount;
                }

                _context.Add(JournalEntries);
                await _context.SaveChangesAsync();
                _context.Update(debitData);
                await _context.SaveChangesAsync();
                _context.Update(creditData);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(JournalEntries);
        }

        //     public async Task<IActionResult> Edit(int? id)
        //     {
        //ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
        //         if (id == null)
        //         {
        //             return NotFound();
        //         }

        //         var JournalEntries = await _context.JournalEntries.FindAsync(id);
        //         if (JournalEntries == null)
        //         {
        //             return NotFound();
        //         }
        //         return View(JournalEntries);
        //     }

        //     [HttpPost]
        //     [ValidateAntiForgeryToken]
        //     public async Task<IActionResult> Edit(int id, JournalEntries_Entity JournalEntries)
        //     {
        //             if (id != JournalEntries.id)
        //             {
        //                 return NotFound();
        //             }

        //             if (ModelState.IsValid)
        //             {
        //                 try
        //                 {
        //                     _context.Update(JournalEntries);
        //                     await _context.SaveChangesAsync();
        //                 }
        //                 catch (DbUpdateConcurrencyException)
        //                 {
        //                     if (!JournalEntriesExists(JournalEntries.id))
        //                     {
        //                         return NotFound();
        //                     }
        //                     else
        //                     {
        //                         throw;
        //                     }
        //                 }
        //                 return RedirectToAction(nameof(Index));
        //             }
        //             return View(JournalEntries);
        //     }

        //     public async Task<IActionResult> Delete(int? id)
        //     {
        //         var JournalEntries = await _context.JournalEntries.FindAsync(id);
        //         _context.JournalEntries.Remove(JournalEntries);
        //         await _context.SaveChangesAsync();
        //         return RedirectToAction(nameof(Index));
        //     }

        //     private bool JournalEntriesExists(int id)
        //     {
        //         return _context.JournalEntries.Any(e => e.id == id);
        //     }
    }
}
