/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Xml.Schema;

namespace Hishab360.DTO.Entity
{
    public class PurchaseAndSales_Entity
    {
		public int id { get; set; }
		public string sl_no { get; set; }
		public int? supplier_id { get; set; }
		
		[ForeignKey("supplier_id")]
		public Supplier_Entity Supplier { get; set; }
        public int? purchase_agent_id { get; set; }

        [ForeignKey("purchase_agent_id")]
        public CommissionAgent_Entity PurchaseAgent { get; set; }
        public int? item_id { get; set; }

        [ForeignKey("item_id")]
        public Item_Entity Items { get; set; }
        public string cc { get; set; }
        public string color { get; set; }
        public string model { get; set; }
        public string engine_no { get; set; }
        public string chasis_no { get; set; }
        public string licence_no { get; set; }
        public string age { get; set; }
        public DateTime? getpass_date { get; set; }
        public string weight { get; set; }
        public string km { get; set; }
        public string one_test { get; set; }
        public string prepars { get; set; }
        public DateTime? purchase_date { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal purchase_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal purchase_commision_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal total_purchase_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal purchase_paid_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal purchase_due_amount { get; set; }
        public string purchase_payment_type { get; set; }
        public string purchase_notes { get; set; }


        // Sales Information
        public int? customer_id { get; set; }

        [ForeignKey("customer_id")]
        public Customer_Entity Customer { get; set; }
        public int? sales_agent_id { get; set; }

        [ForeignKey("sales_agent_id")]
        public CommissionAgent_Entity SalesAgent { get; set; }
        public DateTime? sales_date { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal sales_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal sales_commision_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal total_sales_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal sales_paid_amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal sales_due_amount { get; set; }
        public string sales_payment_type { get; set; }

        // EMI Information
        public int emi_installment_no { get; set; }
        [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
        public decimal emi_amount { get; set; }
        public int? sales_warrenty { get; set; }
        public string sales_notes { get; set; }

    }
}
