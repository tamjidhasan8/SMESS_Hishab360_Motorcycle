using Hishab360.DTO.Entity;
using Hishab360.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class MedicineController : Controller
{
    private readonly ApplicationDbContext _context;
    public MedicineController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        
        ViewBag.Companies = await _context.MedicineCompany
                                .Select(c => c.name)
                                .ToListAsync() ?? new List<string>();

        ViewBag.Generics = await _context.GenericTable
                                .Select(g => g.name)
                                .ToListAsync() ?? new List<string>();

        var medicines = await _context.MedicineName.ToListAsync();
        return View(medicines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(MedicineName_Entity model)
    {
        if (model.id > 0)
            _context.MedicineName.Update(model);
        else
            _context.MedicineName.Add(model);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // For autocompletes
    [HttpGet]
    public async Task<JsonResult> GetCompanies(string term)
    {
        var data = await _context.MedicineCompany
                     .Where(x => x.name.StartsWith(term))
                     .Select(x => new { id = x.id, text = x.name })
                     .ToListAsync();
        return Json(data);
    }

    [HttpGet]
    public async Task<JsonResult> GetGenerics(string term)
    {
        var data = await _context.GenericTable
                     .Where(x => x.name.StartsWith(term))
                     .Select(x => new { id = x.id, text = x.name })
                     .ToListAsync();
        return Json(data);
    }
}