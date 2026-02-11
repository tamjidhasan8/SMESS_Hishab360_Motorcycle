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
using Microsoft.AspNetCore.Authorization;
using System;
using Microsoft.Extensions.Hosting;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class FinanceReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FinanceReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> FinanceEquityReport(DateTime? startdate, DateTime? endDate)
        {
            ViewBag.startdate = startdate;
            ViewBag.endDate = endDate;

            if (!startdate.HasValue || !endDate.HasValue)
            {
                return View(await _context.JournalEntries
                    .Include(t => t.FinancialAccount)
                    .Include(t => t.FinancialAccount1)
                    .OrderByDescending(t => t.id)
                    .ToListAsync());
            }
            else
            {
                return View(await _context.JournalEntries
                    .Include(t => t.FinancialAccount)
                    .Include(t => t.FinancialAccount1)
                    .Where(j => j.posting_date >= startdate && j.posting_date <= endDate.Value)
                    .OrderByDescending(t => t.id)
                    .ToListAsync());
            }
        }

        public async Task<IActionResult> IncomeStatement()
        {
            return View(await _context.FinancialAccount.ToListAsync());
        }
        public async Task<IActionResult> IncomeAndExpenses(DateTime? startdate, DateTime? endDate)
        {
            ViewBag.startdate = startdate;
            ViewBag.endDate = endDate;

            var query = _context.JournalEntries.AsQueryable();

            if (startdate.HasValue && endDate.HasValue)
            {
                query = query.Where(j => j.posting_date >= startdate && j.posting_date <= endDate);
            }

            // Group and aggregate sums for debit accounts
            var debitSums = await query
                .GroupBy(je => je.debit_account_id)
                .Select(g => new { AccountId = g.Key, Amount = g.Sum(je => je.debit_amount) })
                .ToListAsync();

            // Aggregate sums for credit accounts
            var creditSums = await query
                .GroupBy(je => je.credit_account_id)
                .Select(g => new { AccountId = g.Key, Amount = g.Sum(je => je.credit_amount) })
                .ToListAsync();

            // Helper function to get amounts
            decimal GetDebitAmount(int accountId) => debitSums.FirstOrDefault(x => x.AccountId == accountId)?.Amount ?? 0;
            decimal GetCreditAmount(int accountId) => creditSums.FirstOrDefault(x => x.AccountId == accountId)?.Amount ?? 0;

            // Populate ViewBag values
            ViewBag.SalesRevenue = GetCreditAmount(6);
            ViewBag.Purchase = GetDebitAmount(1);
            ViewBag.EmployeeSalary = GetDebitAmount(5);
            ViewBag.OfficeExpenses = GetDebitAmount(14);
            ViewBag.VATTAX = GetDebitAmount(17);
            ViewBag.AccountingAndLegal = GetDebitAmount(19);
            ViewBag.Advertising = GetDebitAmount(20);
            ViewBag.Depreciation = GetDebitAmount(21);
            ViewBag.TransportCost = GetDebitAmount(22);
            ViewBag.Insurance = GetDebitAmount(23);
            ViewBag.InterestExpense = GetDebitAmount(24);
            ViewBag.MaintenanceAndRepairs = GetDebitAmount(25);
            ViewBag.OfficeSupplies = GetDebitAmount(26);
            ViewBag.Postage = GetDebitAmount(27);
            ViewBag.Rent = GetDebitAmount(28);
            ViewBag.ResearchAndDevelopment = GetDebitAmount(29);
            ViewBag.ManagementCost = GetDebitAmount(30);
            ViewBag.TaxesAndLicenses = GetDebitAmount(31);
            ViewBag.Telephone = GetDebitAmount(32);
            ViewBag.Travel = GetDebitAmount(33);
            ViewBag.Utilities = GetDebitAmount(34);
            ViewBag.WebHostingAndDomains = GetDebitAmount(35);
            ViewBag.CarRent = GetDebitAmount(36);
            var TotalExpenses = GetDebitAmount(1) + GetDebitAmount(5) + GetDebitAmount(14) + GetDebitAmount(17) + GetDebitAmount(19) + GetDebitAmount(20) +
                GetDebitAmount(21) + GetDebitAmount(22) + GetDebitAmount(23) + GetDebitAmount(24) + GetDebitAmount(25) + GetDebitAmount(26) +
                GetDebitAmount(27) + GetDebitAmount(28) + GetDebitAmount(29) + GetDebitAmount(30) + GetDebitAmount(31) + GetDebitAmount(32) + GetDebitAmount(33) +
                GetDebitAmount(34) + GetDebitAmount(35) + GetDebitAmount(36);
            ViewBag.TotalExpenses = TotalExpenses;
            ViewBag.RetainedEarning = GetCreditAmount(6)+TotalExpenses;
            return View();
        }

        public async Task<IActionResult> BalanceSheet()
        {
            return View(await _context.FinancialAccount.ToListAsync());
        }

    }
}
