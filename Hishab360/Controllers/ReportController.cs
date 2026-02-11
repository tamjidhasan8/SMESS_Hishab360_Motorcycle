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
    public class ReportController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        public ReportController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Inventory()
        {
            return View();
        }
        public IActionResult Procurement()
        {
            return View();
        }
        public IActionResult Sales()
        {
            return View();
        }
        public IActionResult Finance()
        {
            return View();
        }
    }
}
