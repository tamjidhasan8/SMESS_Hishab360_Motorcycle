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
    public class MoneyTransferController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MoneyTransferController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.MoneyTransfer.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(MoneyTransfer_Entity transection)
        {
           if (transection.id > 0)
            {
                _context.MoneyTransfer.Update(transection);
            }
            else
            {
                _context.MoneyTransfer.Add(transection);
            }
            await _context.SaveChangesAsync();

            int debit_ac = 0;
            decimal debit_amount = 0;
            int credit_ac = 0;
            decimal credit_amount = 0;
            if (transection.transaction_type == "Transfer Bank to Cash")
            {
                debit_ac = 1;
                debit_amount = transection.total_amount ?? 0;
                credit_ac = 2;
                credit_amount = -transection.total_amount ?? 0;
            }
            else if (transection.transaction_type == "Transfer Cash to Bank")
            {
                debit_ac = 2;
                debit_amount = transection.total_amount ?? 0;
                credit_ac = 1;
                credit_amount = -transection.total_amount ?? 0;
            }
            else if (transection.transaction_type == "Deposit to Bank")
            {
                debit_ac = 6;
                debit_amount = transection.total_amount ?? 0;
                credit_ac = 2;
                credit_amount = transection.total_amount ?? 0;
            }
            else if (transection.transaction_type == "Deposit to Cash")
            {
                debit_ac = 6;
                debit_amount = transection.total_amount ?? 0;
                credit_ac = 1;
                credit_amount = transection.total_amount ?? 0;
            }
            else if (transection.transaction_type == "Withdrawal from Bank")
            {
                debit_ac = 9;
                debit_amount = -transection.total_amount ?? 0;
                credit_ac = 2;
                credit_amount = -transection.total_amount ?? 0;
            }
            else if (transection.transaction_type == "Withdrawal from Cash")
            {
                debit_ac = 9;
                debit_amount = -transection.total_amount ?? 0;
                credit_ac = 1;
                credit_amount = -transection.total_amount ?? 0;
            }

            var journal = new JournalEntries_Entity
            {
                description = transection.transaction_type+'-'+ GenerateWarrantyNo(),
                debit_account_id = debit_ac,
                debit_amount = debit_amount,
                credit_account_id = credit_ac,
                credit_amount = credit_amount,
                posting_date = transection.transaction_date,
                document_no = transection.transaction_type + '-' + GenerateWarrantyNo(),
                journal_type = transection.transaction_type,
                notes = "System generated entry."
            };
            _context.JournalEntries.Add(journal);
            await UpdateFinancialAccountBalance(debit_ac, debit_amount);
            await UpdateFinancialAccountBalance(credit_ac, credit_amount);
            await _context.SaveChangesAsync();
            var moneyTransfer = await _context.MoneyTransfer.ToListAsync();
            //return View(moneyTransfer);
            return RedirectToAction("Index");
        }

        [HttpPost]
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
        public static string GenerateWarrantyNo()
        {
            Random random = new Random();
            int randomNumber = random.Next(100000, 999999); // Generates a 6-digit number
            return randomNumber.ToString();
        }
    }
}
