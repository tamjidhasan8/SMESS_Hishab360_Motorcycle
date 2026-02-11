/* Automatic Genareted Controller by Istiak AI */
using Humanizer;
using Hishab360.DAL.Interface;
using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;
using Hishab360.Helper;
using Hishab360.Web.Data;
using Hishab360.Web.Models;
using MailKit.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace Hishab360.Web.Controllers
{
    public class PurchaseAndSalesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PurchaseAndSalesController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: Purchases/Index
        public async Task<IActionResult> Index()
        {
            await LoadDropdowns();

            var purchases = await _context.PurchaseAndSales
                .Include(t => t.Supplier)
                .Include(t => t.Items)
                .Include(t => t.PurchaseAgent).ToListAsync();
            return View(purchases);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PurchaseAndSales_Entity item)
        {
            _context.PurchaseAndSales.Add(item);
            if (item.purchase_due_amount!=0)
            {
                var supplier = await _context.Supplier.FirstOrDefaultAsync(f => f.id == item.supplier_id);
                if (supplier != null)
                {
                    supplier.due_balance += item.purchase_due_amount;
                    _context.Supplier.Update(supplier);
                    await _context.SaveChangesAsync();
                }
            }
            if (item.purchase_agent_id != null)
            {
                var commissionAgent = await _context.CommissionAgent.FirstOrDefaultAsync(f => f.id == item.purchase_agent_id);
                if (commissionAgent != null)
                {
                    commissionAgent.commission_amount += item.purchase_commision_amount;
                    _context.CommissionAgent.Update(commissionAgent);
                    await _context.SaveChangesAsync();
                }
            }
            await LoadDropdowns();
            await _context.SaveChangesAsync();
            //await HandleFinancePostingAsync(item);
            await UpdateInventory(item);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> PurchaseDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchase = await _context.PurchaseAndSales
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseAgent)
                .Include(p => p.Items)
                .FirstOrDefaultAsync(m => m.id == id);

            if (purchase == null)
            {
                return NotFound();
            }

            return View(purchase);
        }
        public async Task<IActionResult> SalesDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchase = await _context.PurchaseAndSales
                .Include(p => p.Supplier)
                .Include(p => p.PurchaseAgent)
                .Include(p => p.Items)
                .FirstOrDefaultAsync(m => m.id == id);

            if (purchase == null)
            {
                return NotFound();
            }

            return View(purchase);
        }
        private async Task LoadDropdowns()
        {
            ViewData["supplier"] = new SelectList(_context.Supplier.OrderByDescending(o => o.id).ToList(), "id", "supplier_name");
            ViewData["commissionAgent"] = new SelectList(_context.CommissionAgent.OrderByDescending(o => o.id).ToList(), "id", "commissionAgent_name");
            ViewData["items"] = new SelectList(_context.Item.OrderByDescending(o => o.id).ToList(), "id", "name");
        }
		private async Task LoadDropdowns2()
		{
			ViewData["supplier"] = new SelectList(_context.Supplier.OrderByDescending(o => o.id).ToList(), "id", "supplier_name");
			ViewData["customer"] = new SelectList(_context.Customer.OrderByDescending(o => o.id).ToList(), "id", "customer_name");
			ViewData["commissionAgent"] = new SelectList(_context.CommissionAgent.OrderByDescending(o => o.id).ToList(), "id", "commissionAgent_name");
			ViewData["items"] = new SelectList(_context.Item.OrderByDescending(o => o.id).ToList(), "id", "name");
		}
		//private async Task HandleFinancePostingAsync(Purchase_Entity purchase)
		//{
		//    PostingSetup_Entity postingSetup = null;
		//    PostingSetup_Entity vatSetup = null;
		//    decimal creditAmount = 0;
		//    decimal creditVAT = 0;
		//    if (purchase.payment_type == "Paid in cash")
		//    {
		//        postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "Purchases (Paid in Cash)");
		//        creditAmount = -purchase.purchase_amount;
		//    }
		//    else if (purchase.payment_type == "Paid by bank transfer")
		//    {
		//        postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "Purchases (Paid by Bank Transfer)");
		//        creditAmount = -purchase.purchase_amount;
		//    }
		//    else if (purchase.payment_type == "Due")
		//    {
		//        postingSetup = _context.PostingSetup.FirstOrDefault(p => p.posting_type == "Purchases (Due)");
		//        creditAmount = purchase.purchase_amount;
		//    }

		//    // Journal Entry
		//    var journal = new JournalEntries_Entity
		//    {
		//        description = "Purchases No.:" + purchase.purchase_no,
		//        debit_account_id = postingSetup.debit_account_id,
		//        debit_amount = -purchase.purchase_amount,
		//        credit_account_id = postingSetup.credit_account_id,
		//        credit_amount = creditAmount,
		//        posting_date = purchase.purchase_date,
		//        document_no = "PE-" + purchase.purchase_no,
		//        journal_type = "Purchases",
		//        notes = "Purchases Entry"
		//    };
		//    _context.JournalEntries.Add(journal);

		//    await UpdateFinancialAccountBalance(postingSetup.debit_account_id, -purchase.purchase_amount);
		//    await UpdateFinancialAccountBalance(postingSetup.credit_account_id, creditAmount);

		//    await _context.SaveChangesAsync();
		//}
		//private async Task UpdateFinancialAccountBalance(int? accountId, decimal amount)
		//{
		//    var account = await _context.FinancialAccount.FirstOrDefaultAsync(f => f.id == accountId);
		//    if (account != null)
		//    {
		//        account.balance += amount;
		//        _context.FinancialAccount.Update(account);
		//        await _context.SaveChangesAsync();
		//    }
		//}
		private async Task UpdateInventory(PurchaseAndSales_Entity purchaseAndSales)
        {
            var itemData = await _context.Item.FirstOrDefaultAsync(i => i.id == purchaseAndSales.item_id);
            itemData.stock_quantity += 1;
            _context.Item.Update(itemData);
            await _context.SaveChangesAsync();

            var storeEntry = new StoreEntry_Entity
            {
                item_id = purchaseAndSales.item_id,
                source_type = "Purchses",
                source_no = purchaseAndSales.sl_no,
                store_price = purchaseAndSales.total_purchase_amount,
                entry_date = purchaseAndSales.purchase_date,
                details = "System Generated Entry"
            };
            _context.StoreEntry.Add(storeEntry);
            await _context.SaveChangesAsync();
        }
		public async Task<IActionResult> Sales(int id)
		{
			await LoadDropdowns2();
			var purchaseAndSales = await _context.PurchaseAndSales.Include(p => p.Supplier).FirstOrDefaultAsync(p=>p.id==id);
			if (purchaseAndSales == null)
			{
				return NotFound();
			}

			return View(purchaseAndSales);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
        public async Task<IActionResult> Sales(int id, PurchaseAndSales_Entity model)
        {
            var existing = await _context.PurchaseAndSales.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            // Sales Information
            existing.customer_id = model.customer_id ?? existing.customer_id;
            existing.sales_agent_id = model.sales_agent_id ?? existing.sales_agent_id;
            existing.sales_date = model.sales_date ?? existing.sales_date;
            existing.sales_amount = model.sales_amount != 0 ? model.sales_amount : existing.sales_amount;
            existing.sales_commision_amount = model.sales_commision_amount != 0 ? model.sales_commision_amount : existing.sales_commision_amount;
            existing.total_sales_amount = model.total_sales_amount != 0 ? model.total_sales_amount : existing.total_sales_amount;
            existing.sales_paid_amount = model.sales_paid_amount != 0 ? model.sales_paid_amount : existing.sales_paid_amount;
            existing.sales_due_amount = model.sales_due_amount != 0 ? model.sales_due_amount : existing.sales_due_amount;

            // Payment Type Logic
            if (existing.sales_due_amount == 0)
            {
                existing.sales_payment_type = "Paid";
                existing.emi_installment_no = 0;
                existing.emi_amount = 0;
            }
            else
            {
                existing.sales_payment_type = "EMI";
                // EMI Information (null validation)
                existing.emi_installment_no = model.emi_installment_no != 0 ? model.emi_installment_no : existing.emi_installment_no;
                existing.emi_amount = model.emi_amount != 0 ? model.emi_amount : existing.emi_amount;
            }

            // Other fields
            existing.sales_warrenty = model.sales_warrenty ?? existing.sales_warrenty;
            existing.sales_notes = !string.IsNullOrEmpty(model.sales_notes) ? model.sales_notes : existing.sales_notes;

            await InsertWarrentyandEMI(existing);


            _context.Update(existing);
            await _context.SaveChangesAsync();


            


            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DuePayment(int id)
        {
            await LoadDropdowns2();
            var purchaseAndSales = await _context.PurchaseAndSales.Include(p => p.Supplier).FirstOrDefaultAsync(p => p.id == id);
            if (purchaseAndSales == null)
            {
                return NotFound();
            }

            return View(purchaseAndSales);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DuePayment(int id, PurchaseAndSales_Entity model)
        {
            var existing = await _context.PurchaseAndSales.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }
            var paid = model.purchase_paid_amount - existing.purchase_paid_amount;
            // Sales Information
            existing.purchase_paid_amount = model.purchase_paid_amount != 0 ? model.purchase_paid_amount : existing.purchase_paid_amount;
            existing.purchase_due_amount = model.purchase_due_amount != 0 ? model.purchase_due_amount : existing.purchase_due_amount;

            // Payment Type Logic
            if (existing.purchase_due_amount == 0)
            {
                existing.purchase_payment_type = "Paid";
            }
            else
            {
                existing.purchase_payment_type = "Due";
            }

            if (paid != 0)
            {
                var supplier = await _context.Supplier.FirstOrDefaultAsync(f => f.id == existing.supplier_id);
                if (supplier != null)
                {
                    supplier.due_balance -= paid;
                    _context.Supplier.Update(supplier);
                    await _context.SaveChangesAsync();
                }
            }

            _context.Update(existing);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private async Task InsertWarrentyandEMI(PurchaseAndSales_Entity model)
        {
            if (model.sales_due_amount != 0)
            {
                var customer = await _context.Customer.FirstOrDefaultAsync(f => f.id == model.customer_id);
                if (customer != null)
                {
                    customer.due_balance += model.purchase_due_amount;
                    _context.Customer.Update(customer);
                    await _context.SaveChangesAsync();
                }
            }
            if (model.sales_agent_id != null)
            {
                var commissionAgent = await _context.CommissionAgent.FirstOrDefaultAsync(f => f.id == model.sales_agent_id);
                if (commissionAgent != null)
                {
                    commissionAgent.commission_amount += model.sales_commision_amount;
                    _context.CommissionAgent.Update(commissionAgent);
                    await _context.SaveChangesAsync();
                }
            }

            //EMI Entry
            if (model.sales_payment_type == "EMI")
            {
                // Create EMI entry
                var emi = new EMI_Entity
                {
                    emi_no = "EMI-" + model.sl_no,
                    sales_id = model.id,
                    customer_id = model.customer_id,
                    start_date = model.sales_date,
                    end_date = model.sales_date?.AddMonths((int)model.emi_installment_no),
                    next_installments_date = model.sales_date?.AddMonths(1),
                    principal_amount = model.sales_due_amount,
                    total_installments = model.emi_installment_no,
                    emi_amount = model.emi_amount,
                    paid_installments = 0,
                    paid_amount = 0.0m,
                    late_fee = 0.0m,
                    status = "Active",
                    notes = "Auto Generated EMI Entry from Sales"
                };
                _context.EMI.Add(emi);
                await _context.SaveChangesAsync();
            }
            //warranty Entry
            if (model.sales_warrenty > 0)
            {
                var warrantyData = new Warranty_Entity
                {
                    warranty_no = "W-" + model.sl_no,
                    sales_id = model.id,
                    sales_date = model.sales_date,
                    warranty_months = (int)model.sales_warrenty,
                    warranty_expiry_date = model.sales_date?.AddMonths((int)model.sales_warrenty),
                    status = "Active",
                    claim_date = null,
                    notes = "Auto Generated Warrenty Entry from Sales"
                };
                _context.Warranty.Add(warrantyData);
                _context.SaveChanges();
            }

        }

        public async Task<IActionResult> CustomerCopy(int id)
        {
            var data = await _context.PurchaseAndSales
                .Include(p => p.Customer)
                .Include(p => p.SalesAgent)
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.id == id);

            if (data == null)
            {
                return NotFound();
            }

            return View("CustomerCopy", data); // View must be Views/PurchaseAndSales/CustomerCopy.cshtml
        }

    }

}
