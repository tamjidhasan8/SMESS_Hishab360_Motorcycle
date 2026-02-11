/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class SalesPayments_Entity
    {
		 public int id { get; set; }
         public string payment_no { get; set; }
         public int? sales_id { get; set; }
		
		 [ForeignKey("sales_id")]
		 public PurchaseAndSales_Entity Sales { get; set; }
		 public DateTime? payment_date { get; set; }
		 public decimal payment_amount { get; set; }
		 public string payment_method { get; set; }
		 public string payment_reference { get; set; }
		 public string notes { get; set; }
    }
}
