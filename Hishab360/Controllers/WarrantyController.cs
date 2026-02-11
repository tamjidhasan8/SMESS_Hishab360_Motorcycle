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
    public class WarrantyController : Controller
    {
        private readonly ApplicationDbContext _context;
        public WarrantyController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["sales"] = new SelectList(_context.PurchaseAndSales.OrderByDescending(o => o.id).ToList(), "id", "sl_no");
            ViewData["customer"] = new SelectList(_context.Customer.OrderByDescending(o => o.id).ToList(), "id", "customer_name");
            return View(await _context.Warranty.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Warranty_Entity warranty)
        {
            ViewData["sales"] = new SelectList(_context.PurchaseAndSales.OrderByDescending(o => o.id).ToList(), "id", "sl_no");
            ViewData["customer"] = new SelectList(_context.Customer.OrderByDescending(o => o.id).ToList(), "id", "customer_name");
            if (warranty.id > 0)
            {
                var existingWarranty = await _context.Warranty.FindAsync(warranty.id);
                if (existingWarranty == null)
                {
                    return NotFound();
                }
                existingWarranty.status = warranty.status;
                existingWarranty.claim_date = warranty.claim_date;
                existingWarranty.notes = warranty.notes;

                _context.Warranty.Update(existingWarranty);
            }
            else
            {
                return RedirectToAction("Index");
            }
            await _context.SaveChangesAsync();

            var warrantys = await _context.Warranty.ToListAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            var warranty = await _context.Warranty.FindAsync(id);
            _context.Warranty.Remove(warranty);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
