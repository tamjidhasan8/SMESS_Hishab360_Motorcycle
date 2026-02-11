using Hishab360.Web.Data;
using Hishab360.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Hishab360.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {

            //Section 1: Financial Data
            var totalPurchaseThisYear = _context.PurchaseAndSales
                .Where(s => s.purchase_date.HasValue && s.purchase_date.Value.Year == DateTime.Now.Year)
                .Sum(s => (decimal?)s.total_purchase_amount ?? 0);
            var totalPurchaseDue = _context.PurchaseAndSales
                .Sum(s => (decimal?)s.purchase_due_amount ?? 0);
            var totalSalesThisYear = _context.PurchaseAndSales
                .Where(s => s.purchase_date.HasValue && s.purchase_date.Value.Year == DateTime.Now.Year)
                .Sum(s => (decimal?)s.total_sales_amount ?? 0);
            var totalSalesDue = _context.PurchaseAndSales
                .Sum(s => (decimal?)s.sales_due_amount ?? 0);

            ViewBag.totalPurchaseThisYear = Math.Round(totalPurchaseThisYear, 0);
            ViewBag.totalPurchaseDue = Math.Round(totalPurchaseDue, 0);
            ViewBag.totalSalesThisYear = Math.Round(totalSalesThisYear, 0);
            ViewBag.totalSalesDue = Math.Round(totalSalesDue, 0);

            //Section 2: Sales Data
            var totalsalescountCM = _context.PurchaseAndSales
                .Where(s => s.sales_date.HasValue && s.sales_date.Value.Month == DateTime.Now.Month)
                .Count();
            var totalpurchasescountCM = _context.PurchaseAndSales
                .Where(s => s.purchase_date.HasValue && s.purchase_date.Value.Month == DateTime.Now.Month)
                .Count();
            var runningEmis = _context.EMI
                .Where(e => e.status == "Running")
                .Count();
            var totalExpenses = _context.DailyExpense
                .Where(s => s.expense_date.HasValue && s.expense_date.Value.Month == DateTime.Now.Month)
                .Sum(s => s.total_amount ?? 0);
            ViewBag.CurrentMonthSalesCount = totalsalescountCM;
            ViewBag.CurrentMonthPurchaseCount = totalpurchasescountCM;
            ViewBag.RunningEmis = runningEmis;
            ViewBag.TotalExpenses = totalExpenses;

            //Section 3: Group sales data by month and get sum of final_amount
            var monthlySales = _context.PurchaseAndSales
                .Where(s => s.sales_date.HasValue && s.sales_date.Value.Year == DateTime.Now.Year)
                .GroupBy(s => s.sales_date.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalSales = g.Sum(x => (decimal?)x.sales_amount ?? 0)
                })
                .OrderBy(x => x.Month)
                .ToList();

            // Convert month numbers to month names
            var labels = monthlySales.Select(x => new DateTime(1, x.Month, 1).ToString("MMMM")).ToList();
            var data = monthlySales.Select(x => x.TotalSales).ToList();

            //Section 4: Sales related data
            var totalSalesCount = _context.PurchaseAndSales.Where(p=>p.sales_amount!=0).Count();
            var totalDueSales = _context.PurchaseAndSales.Where(s => s.sales_payment_type == "EMI").Count();
            var totalPaidSales = _context.PurchaseAndSales.Where(s => s.sales_payment_type == "Paid").Count();
            var totalPurchaseCount = _context.PurchaseAndSales.Count();
            var totalDuePurchase = _context.PurchaseAndSales.Where(s => s.purchase_payment_type == "Due").Count();
            var totalPaidPurchase = _context.PurchaseAndSales.Where(s => s.purchase_payment_type == "Paid").Count();

            ViewBag.TotalSalesCount = totalSalesCount;
            ViewBag.TotalDueSales = totalDueSales;
            ViewBag.TotalPaidSales = totalPaidSales;
            ViewBag.TotalPurchaseCount = totalPurchaseCount;
            ViewBag.TotalDuePurchase = totalDuePurchase;
            ViewBag.TotalPaidPurchase = totalPaidPurchase;

            var totalSalesRevenue = _context.PurchaseAndSales
                .Where(s => s.sales_amount != 0)
                .Sum(s => (decimal?)s.total_sales_amount ?? 0);
            var totalPurchaseCost = _context.PurchaseAndSales
                .Where(s => s.sales_amount != 0)
                .Sum(s => (decimal?)s.total_purchase_amount ?? 0);
            var totalProfit = totalSalesRevenue - totalPurchaseCost;

            ViewBag.TotalSalesRevenue = Math.Round(totalSalesRevenue, 0);
            ViewBag.TotalPurchaseCost = Math.Round(totalPurchaseCost, 0);
            ViewBag.TotalProfit = Math.Round(totalProfit, 0);

            //Section 5: Inventory related data
            var totalItems = _context.Item.Count();
            var totalCustomers = _context.Customer.Count();
            var totalSuppliers = _context.Supplier.Count();
            var totalAgent = _context.CommissionAgent.Count();
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.TotalSuppliers = totalSuppliers;
            ViewBag.TotalAgent = totalAgent;

            //Section 6: EMI Table data
            var runningEmiTbl = _context.EMI
            .Include(e => e.Customers)
            .Where(e => e.status == "Running")
            .OrderBy(e => e.next_installments_date)
            .ToList();
            ViewBag.RunningEmiTbl = runningEmiTbl;

            ViewBag.Labels = labels;
            ViewBag.Data = data;
            
            return View();
        }

        public IActionResult Attendance()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Attendance([FromBody] JsonElement allData)
        {
            if (allData.ValueKind == JsonValueKind.Object)
            {
                return Json("S");
            }

            return Json("Invalid JSON data.");
        }
        public IActionResult HR()
        {
            return View();
        }
        public IActionResult Sales()
        {
            return View();
        }
        public IActionResult Purchases()
        {
            return View();
        }
        public IActionResult Finance()
        {
            return View();
        }
        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
