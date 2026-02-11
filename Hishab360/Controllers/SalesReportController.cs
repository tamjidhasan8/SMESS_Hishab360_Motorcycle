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
    public class SalesReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SalesReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> SaleswiseCustomerPayment()
        {
            

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaleswiseReportResult(int sales_id)
        {

            // Fetch report data based on selected sales_id
            var payments = await _context.SalesPayments
                                 .Where(p => p.sales_id == sales_id)
                                 .ToListAsync();
            var sales = await _context.PurchaseAndSales
                            .Include(t => t.Customer)
                            .FirstOrDefaultAsync(o => o.id == sales_id);
            ViewData["salesData"] = sales;
            ViewData["TotalPaymentAmount"] = payments.Sum(p => p.payment_amount);
           // ViewData["TotalDueAmount"] = sales.pu- sales.discount_amount - payments.Sum(p => p.payment_amount);
            ViewBag.SelectedOrder = sales_id;

            return View(payments); // Redirect to a new view that will show the report
        }

    }
}
