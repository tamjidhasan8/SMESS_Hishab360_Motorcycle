/* Automatic Genareted Class by Istiak AI */
using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hishab360.DTO.Entity
{
    public class EMI_Entity
    {
        public int id { get; set; }
        public string emi_no { get; set; }
        public int? sales_id { get; set; }

        [ForeignKey("sales_id")]
        public PurchaseAndSales_Entity Sales { get; set; }
        public int? customer_id { get; set; }

        [ForeignKey("customer_id")]
        public Customer_Entity Customers { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? principal_amount { get; set; }
        public DateTime? start_date { get; set; }
        public int? total_installments { get; set; }
        public DateTime? end_date { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal? emi_amount { get; set; }
        public int? paid_installments { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? paid_amount { get; set; }
        public DateTime? next_installments_date { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal? late_fee { get; set; }
        public string status { get; set; }
        public string notes { get; set; }
    }
}
