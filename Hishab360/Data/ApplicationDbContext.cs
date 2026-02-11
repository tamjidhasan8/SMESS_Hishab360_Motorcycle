using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Hishab360.Web.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity.Module_Builder;
using Hishab360.DTO.Entity;
using Microsoft.AspNetCore.Identity;

namespace Hishab360.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee_Entity> Employee { get; set; }
        public DbSet<FinancialAccount_Entity> FinancialAccount { get; set; }
        public DbSet<PostingSetup_Entity> PostingSetup { get; set; }
        public DbSet<Item_Entity> Item { get; set; }
        public DbSet<Customer_Entity> Customer { get; set; }
        public DbSet<JournalEntries_Entity> JournalEntries { get; set; }
        public DbSet<Supplier_Entity> Supplier { get; set; }
        public DbSet<PurchaseAndSales_Entity> PurchaseAndSales { get; set; }
        public DbSet<CommissionAgent_Entity> CommissionAgent { get; set; }
        public DbSet<StoreEntry_Entity> StoreEntry { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<SalesItems_Entity> SalesItems { get; set; }
        public DbSet<Warranty_Entity> Warranty { get; set; }
        public DbSet<SalesPayments_Entity> SalesPayments { get; set; }
        public DbSet<EMI_Entity> EMI { get; set; }
        public DbSet<DailyExpense_Entity> DailyExpense { get; set; }
        public DbSet<MoneyTransfer_Entity> MoneyTransfer { get; set; }
        public DbSet<Sms_Entity> Sms { get; set; }
        public DbSet<MedicineCompany_Entity> MedicineCompany { get; set; }
        public DbSet<GenericTable_Entity> GenericTable { get; set; }
        public DbSet<MedicineName_Entity> MedicineName { get; set; }
    }
}