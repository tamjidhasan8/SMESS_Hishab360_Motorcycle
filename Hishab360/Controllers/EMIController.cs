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
using System;

namespace Hishab360.Web.Controllers
{
    public class EMIController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EMIController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["sales"] = new SelectList(_context.PurchaseAndSales.OrderByDescending(o => o.id).ToList(), "id", "sl_no");
            ViewData["customer"] = new SelectList(_context.Customer.OrderByDescending(o => o.id).ToList(), "id", "customer_name");
            return View(await _context.EMI.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(EMI_Entity emi)
        {
            ViewData["sales"] = new SelectList(_context.PurchaseAndSales.OrderByDescending(o => o.id).ToList(), "id", "sl_no");
            ViewData["customer"] = new SelectList(_context.Customer.OrderByDescending(o => o.id).ToList(), "id", "customer_name");
            if (emi.id > 0)
            {
                var existingEmi = await _context.EMI.FindAsync(emi.id);
                if (existingEmi == null)
                {
                    return NotFound();
                }
                existingEmi.late_fee = emi.late_fee;
                existingEmi.notes = emi.notes;
                _context.EMI.Update(existingEmi);
            }
            else
            {
                return RedirectToAction("Index");
            }
            await _context.SaveChangesAsync();

            var emis = await _context.EMI.ToListAsync();
            //return View(emis);
            return RedirectToAction("Index");
        }

        //[HttpPost]
        //public async Task<IActionResult> Pay(int? id)
        //{
        //    var emi = await _context.EMI.FindAsync(id);
        //    emi.paid_installments += 1;
        //    emi.paid_amount += emi.emi_amount ?? 0;
        //    emi.next_installments_date = emi.next_installments_date?.AddMonths(1);
        //    if (emi.paid_installments >= emi.total_installments)
        //    {
        //        emi.status = "Paid";
        //    }
        //    else
        //    {
        //        emi.status = "Running";
        //    }
        //    var dailySales = await _context.DailySales.FindAsync(emi.sales_id);
        //    //Add Sales Payment Entry for EMI Payment
        //    var salesPayments = new SalesPayments_Entity
        //    {
        //        payment_no = "EMI Payment Sales No.:" + dailySales.sales_no,
        //        sales_id = emi.sales_id,
        //        payment_date = DateTime.Now,
        //        payment_amount = emi.emi_amount ?? 0,
        //        payment_method = "EMI in Cash",
        //        payment_reference = emi.emi_no,
        //        notes = "System Generated Payment"
        //    };
        //    _context.SalesPayments.Add(salesPayments);
        //    await _context.SaveChangesAsync();

        //    // Handle Finance Posting for EMI Payment
        //    var postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "EMI Payment");
        //    // Journal Entry
        //    var journal = new JournalEntries_Entity
        //    {
        //        description = "EMI Payment Sales No.:" + dailySales.sales_no,
        //        debit_account_id = postingSetup.debit_account_id,
        //        debit_amount = emi.emi_amount ?? 0,
        //        credit_account_id = postingSetup.credit_account_id,
        //        credit_amount = -emi.emi_amount ?? 0,
        //        posting_date = DateTime.Now,
        //        document_no = "SPayment-" + dailySales.sales_no,
        //        journal_type = "Sales Payment",
        //        notes = "Sales Payment Entry"
        //    };
        //    _context.JournalEntries.Add(journal);
        //    await UpdateFinancialAccountBalance(postingSetup.debit_account_id, emi.emi_amount ?? 0);
        //    await UpdateFinancialAccountBalance(postingSetup.credit_account_id, -emi.emi_amount ?? 0);
        //    await _context.SaveChangesAsync();

        //    _context.EMI.Update(emi);
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}
        private async Task UpdateFinancialAccountBalance(int? accountId, decimal amount)
        {
            var account = await _context.FinancialAccount.FirstOrDefaultAsync(f => f.id == accountId);
            if (account != null)
            {
                account.balance += amount;
                _context.FinancialAccount.Update(account);
                await _context.SaveChangesAsync();
            }
        }
    }
}
