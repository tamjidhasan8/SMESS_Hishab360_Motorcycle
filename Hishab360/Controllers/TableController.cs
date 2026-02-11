using Hishab360.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity.Module_Builder;
using System.IO;
using Newtonsoft.Json;

namespace Hishab360.Web.Controllers
{
    public class TableController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISqlInfo_Repository _sqlInfo_Repository;
        private readonly IDynamicCodeGenerator_Repository _dynamicCodeGenerator_Repository;
        public TableController(ApplicationDbContext context, ISqlInfo_Repository sqlInfo_Repository, IDynamicCodeGenerator_Repository dynamicCodeGenerator_Repository)
        {
            _context = context;
            _sqlInfo_Repository = sqlInfo_Repository;
            _dynamicCodeGenerator_Repository = dynamicCodeGenerator_Repository;
        }

        public IActionResult Index()
        {
            var tablesName = _sqlInfo_Repository.GetTableNames();
            ViewData["TableNames"] = new SelectList(tablesName);

            return View();
        }
        public IActionResult TableDesign(string tableName)
        {
            var tableColumns = _sqlInfo_Repository.GetTableDesign(tableName);
            ViewData["TableName"] = tableName;
            return View(tableColumns);
        }
        public IActionResult UpdateTableDesign(List<TableDesign_Entity> tableDesign,string tableName)
        {
            // Call the method to generate and save the dynamic model
            _dynamicCodeGenerator_Repository.GenerateAndSaveDynamicModel(tableName, tableDesign);
            _dynamicCodeGenerator_Repository.GenerateAndSaveDynamicController(tableName, tableDesign);
            _dynamicCodeGenerator_Repository.GenerateAndSaveDynamicView(tableName, tableDesign);
            //Console.WriteLine(spacedString);
            return RedirectToAction("index", "Home");
        }
        
    }
}

