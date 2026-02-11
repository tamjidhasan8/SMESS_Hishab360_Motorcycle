/* Automatic Genareted Controller by Istiak AI */
using Hishab360.DAL.Interface;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.WebPages;

namespace Hishab360.Web.Controllers
{
    public class SalesPaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SalesPaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["sales"] = new SelectList(_context.PurchaseAndSales.OrderByDescending(o => o.id).ToList(), "id", "sl_no");
            return View(await _context.SalesPayments.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Index(SalesPayments_Entity salesPayment)
        {
            ViewData["sales"] = new SelectList(_context.PurchaseAndSales.OrderByDescending(o => o.id).ToList(), "id", "sl_no");
            if (salesPayment.id > 0)
            {
                //_context.SalesPayments.Update(salesPayment);
            }
            else
            {
                if (salesPayment.payment_method == "EMI in Cash")
                {
                    string note = await UpdateEMIBalance(salesPayment.sales_id, salesPayment.payment_amount);
                    var purchaseAndSales = await _context.PurchaseAndSales.FirstOrDefaultAsync(f => f.id == salesPayment.sales_id);
                    var customer = await _context.Customer.FirstOrDefaultAsync(f => f.id == purchaseAndSales.customer_id);
                    if (customer != null)
                    {
                        customer.due_balance -= salesPayment.payment_amount;
                        _context.Customer.Update(customer);
                        await _context.SaveChangesAsync();
                    }
                    
                    if (purchaseAndSales != null)
                    {
                        purchaseAndSales.sales_paid_amount += salesPayment.payment_amount;
                        purchaseAndSales.sales_due_amount -= salesPayment.payment_amount;
                        _context.Customer.Update(customer);
                        note = note + " Total Amount-" + purchaseAndSales.sales_amount + ",Paid-" + purchaseAndSales.sales_paid_amount + ",Due-" + purchaseAndSales.sales_due_amount;
                        await _context.SaveChangesAsync();
                    }
                    if (note != "")
                    {
                        salesPayment.notes = note;
                    }
                }
                else
                {
                    salesPayment.notes = "EMI Payment Entry";
                }
                _context.SalesPayments.Add(salesPayment);
            }
            //await HandleFinancePostingAsync(salesPayment);

            await _context.SaveChangesAsync();
            var salesPayments = await _context.SalesPayments.ToListAsync();
            return View(salesPayments);
        }
        //private async Task HandleFinancePostingAsync(SalesPayments_Entity payment)
        //{
        //    PostingSetup_Entity postingSetup = null;
        //    if (payment.payment_method == "Paid in cash")
        //    {
        //        postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "Sales Due Payment (Cash)");
        //    }
        //    else if (payment.payment_method == "Paid by bank transfer")
        //    {
        //        postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "Sales Due Payment (Bank)");
        //    }
        //    else if (payment.payment_method == "EMI in Cash")
        //    {
        //        postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "EMI Payment");

        //    }

        //    // Journal Entry
        //    var journal = new JournalEntries_Entity
        //    {
        //        description = "Due Payment Sales No.:" + payment.Sales.sales_no,
        //        debit_account_id = postingSetup.debit_account_id,
        //        debit_amount = payment.payment_amount,
        //        credit_account_id = postingSetup.credit_account_id,
        //        credit_amount = -payment.payment_amount,
        //        posting_date = payment.payment_date,
        //        document_no = "SPayment-" + payment.Sales.sales_no,
        //        journal_type = "Sales Payment",
        //        notes = "Sales Payment Entry"
        //    };
        //    _context.JournalEntries.Add(journal);

        //    await UpdateFinancialAccountBalance(postingSetup.debit_account_id, payment.payment_amount);
        //    await UpdateFinancialAccountBalance(postingSetup.credit_account_id, -payment.payment_amount);
        //    await _context.SaveChangesAsync();
        //}
        //private async Task UpdateFinancialAccountBalance(int? accountId, decimal amount)
        //{
        //    var account = await _context.FinancialAccount.FirstOrDefaultAsync(f => f.id == accountId);
        //    if (account != null)
        //    {
        //        account.balance += amount;
        //        _context.FinancialAccount.Update(account);
        //        await _context.SaveChangesAsync();
        //    }
        //}
        private async Task<string> UpdateEMIBalance(int? salesId, decimal amount)
        {
            var emi = await _context.EMI.FirstOrDefaultAsync(e => e.sales_id == salesId);
            if (emi != null)
            {
                decimal dueAmount = 0;
                decimal advanceAmount = 0;

                emi.status = (emi.paid_installments >= emi.total_installments) ? "Paid" : "Running";

                //if (emi.next_installments_date.HasValue && emi.next_installments_date.Value <= DateTime.Now)
                //{
                    DateTime? startDate = emi.start_date;
                    DateTime today = DateTime.Today;
                    int emiCount = 0;
                    
                    emi.paid_amount += amount;
                    emi.paid_installments = (int)(emi.paid_amount / emi.emi_amount);
                    emi.next_installments_date = emi.start_date?.AddMonths((int)emi.paid_installments+1) > emi.end_date
                    ? emi.end_date
                    : emi.start_date?.AddMonths((int)emi.paid_installments);

                if (startDate.HasValue)
                    {
                        DateTime sDate = startDate.Value;
                        emiCount = ((today.Year - sDate.Year) * 12) + today.Month - sDate.Month;
                        if (today.Day >= sDate.Day) emiCount++;
                    }

                    decimal totalShouldPay = (emi.emi_amount ?? 0) * emiCount;
                    decimal totalPaid = emi.paid_amount ?? 0;

                    if (totalPaid < totalShouldPay)
                    {
                        dueAmount = totalShouldPay - totalPaid;
                    }
                    else if (totalPaid > totalShouldPay)
                    {
                        advanceAmount = totalPaid - totalShouldPay;
                    }
                //}
                if (dueAmount > 0)
                {
                    emi.notes = $"Due Amount: {dueAmount:F2} Taka";
                }
                else if (advanceAmount > 0)
                {
                    emi.notes = $"Advance Amount: {advanceAmount:F2} Taka";
                }
                else
                {
                    emi.notes = "";
                }

                _context.EMI.Update(emi);
                await _context.SaveChangesAsync();
                return emi.notes;
            }

            return "";
        }
        public async Task<IActionResult> Receipt(int? id)
        {
            var salesPayments = await _context.SalesPayments.FindAsync(id);
            var sales = await _context.PurchaseAndSales.FindAsync(salesPayments.sales_id);
            var Customer = await _context.Customer.FindAsync(sales.customer_id);
            ViewBag.Sales = sales.sl_no;
            ViewBag.Customer = Customer.customer_name;
            ViewBag.CustomerPhone = Customer.phone;
            return View(salesPayments);
        }
    }
}
