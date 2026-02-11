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
    public class PostingSetupController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PostingSetupController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.PostingSetup
				.Include(t => t.FinancialAccount)
				.Include(t => t.FinancialAccount1).ToListAsync());
        }

        public IActionResult Create()
        {
			ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
			//ViewData["financialaccount1"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostingSetup_Entity PostingSetup)
        {
            if (ModelState.IsValid)
            {
			ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
			//ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
                _context.Add(PostingSetup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(PostingSetup);
        }

        public async Task<IActionResult> Edit(int? id)
        {
			ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
			//ViewData["financialaccount"] = new SelectList(_context.FinancialAccount.ToList(), "id", "account_name");
            if (id == null)
            {
                return NotFound();
            }

            var PostingSetup = await _context.PostingSetup.FindAsync(id);
            if (PostingSetup == null)
            {
                return NotFound();
            }
            return View(PostingSetup);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PostingSetup_Entity PostingSetup)
        {
                if (id != PostingSetup.id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(PostingSetup);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!PostingSetupExists(PostingSetup.id))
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
                return View(PostingSetup);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var PostingSetup = await _context.PostingSetup.FindAsync(id);
            _context.PostingSetup.Remove(PostingSetup);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PostingSetupExists(int id)
        {
            return _context.PostingSetup.Any(e => e.id == id);
        }
    }
}
