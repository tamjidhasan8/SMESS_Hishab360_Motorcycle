/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class Warranty_Entity
    {
		 public int id { get; set; }
		 public string warranty_no { get; set; }
         public int? sales_id { get; set; }

         [ForeignKey("sales_id")]
         public PurchaseAndSales_Entity Sales { get; set; }
         public DateTime? sales_date { get; set; }
         public int warranty_months { get; set; }
         public DateTime? warranty_expiry_date { get; set; }
         public string status { get; set; }
         public DateTime? claim_date { get; set; }
         public string notes { get; set; }
    }
}
