/* Automatic Genareted Controller by Tamjid AI */
using Hishab360.DTO.Entity;
//using Hishab360.Web.Data;
using Hishab360.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Hishab360.Controllers
{
    public class SmsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SmsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- Views ---

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Configuration()
        {
            ViewBag.ActiveMenu = "Sms";
            ViewBag.ActiveSubMenu = "Configuration";

            var data = await _context.Sms.OrderByDescending(x => x.id).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Subscription()
        {
            ViewBag.ActiveMenu = "Sms";
            ViewBag.ActiveSubMenu = "Subscription";

            var data = await _context.Sms.OrderByDescending(x => x.id).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Details()
        {
            ViewBag.ActiveMenu = "Sms";
            ViewBag.ActiveSubMenu = "Details";

            var data = await _context.Sms.OrderByDescending(x => x.id).ToListAsync();
            return View(data);
        }

        // --- CRUD ---

        public async Task<IActionResult> Save(Sms_Entity model, string returnTo)
        {
            if (model.sent_date_time == null || model.sent_date_time == DateTime.MinValue)
            {
                model.sent_date_time = DateTime.Now;
            }

            if (model.id > 0)
                _context.Sms.Update(model);
            else
                _context.Sms.Add(model);

            await _context.SaveChangesAsync();

            // ✅ Send SMS after saving
            var smsSent = await SendSmsAsync(model.receiver_number, model.message);

            if (smsSent)
                TempData["Message"] = "SMS sent successfully!";
            else
                TempData["Error"] = "Failed to send SMS.";

            return RedirectToAction(returnTo);
        }

        private async Task<bool> SendSmsAsync(string phoneNumber, string message)
    {
        try
        {
            using (var client = new HttpClient())
            {
                var requestData = new
                {
                    to = phoneNumber,
                    body = message
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(requestData),
                    Encoding.UTF8,
                    "application/json"
                );

                // Replace with your actual SMS API endpoint
                var response = await client.PostAsync("https://api.yoursmsprovider.com/send", content);

                return response.IsSuccessStatusCode;
            }
        }
        catch (Exception ex)
        {
            // Optionally log: Console.WriteLine(ex.Message);
            return false;
        }
    }


    public async Task<IActionResult> Edit(int id, string returnTo)
        {
            var sms = await _context.Sms.FindAsync(id);
            ViewBag.EditItem = sms;

            return View(returnTo, await _context.Sms.OrderByDescending(x => x.id).ToListAsync());
        }

        public async Task<IActionResult> Delete(int id, string returnTo)
        {
            var sms = await _context.Sms.FindAsync(id);
            if (sms != null)
            {
                _context.Sms.Remove(sms);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(returnTo);
        }
    }
}
