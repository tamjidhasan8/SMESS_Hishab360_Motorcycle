/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class SalesItems_Entity
    {
		 public int id { get; set; }
		 public int sales_id { get; set; }
		 public string sales_no { get; set; }
		 public int item_id { get; set; }
		
		 [ForeignKey("item_id")]
		 public Item_Entity Items { get; set; }
		 public decimal quantity { get; set; }
		 public decimal unit_price { get; set; }
		 public decimal total_price { get; set; }
    }
}
