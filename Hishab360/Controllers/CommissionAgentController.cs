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
    public class CommissionAgentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CommissionAgentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        public async Task<IActionResult> Index()
        {
            // Optional dropdown support, if needed:
            // ViewData["items"] = new SelectList(_context.Item.OrderByDescending(o => o.id).ToList(), "id", "name");

            var agents = await _context.CommissionAgent.ToListAsync();
            return View(agents);
        }

        // POST: Create or Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CommissionAgent_Entity model)
        {
            if (model.id > 0)
            {
                _context.CommissionAgent.Update(model);
            }
            else
            {
                _context.CommissionAgent.Add(model);
            }

            await _context.SaveChangesAsync();

            var agents = await _context.CommissionAgent.ToListAsync();
            return RedirectToAction("Index");
        }

        // POST: Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var agent = await _context.CommissionAgent.FindAsync(id);
            if (agent != null)
            {
                _context.CommissionAgent.Remove(agent);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

    }
}
