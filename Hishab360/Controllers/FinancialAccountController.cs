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
    public class FinancialAccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FinancialAccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.FinancialAccount.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinancialAccount_Entity FinancialAccount)
        {
            if (ModelState.IsValid)
            {
                _context.Add(FinancialAccount);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(FinancialAccount);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var FinancialAccount = await _context.FinancialAccount.FindAsync(id);
            if (FinancialAccount == null)
            {
                return NotFound();
            }
            return View(FinancialAccount);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FinancialAccount_Entity FinancialAccount)
        {
                if (id != FinancialAccount.id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(FinancialAccount);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!FinancialAccountExists(FinancialAccount.id))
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
                return View(FinancialAccount);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var FinancialAccount = await _context.FinancialAccount.FindAsync(id);
            _context.FinancialAccount.Remove(FinancialAccount);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FinancialAccountExists(int id)
        {
            return _context.FinancialAccount.Any(e => e.id == id);
        }
    }
}
