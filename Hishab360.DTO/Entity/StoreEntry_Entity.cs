/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class StoreEntry_Entity
    {
		 public int id { get; set; }
         public int? item_id { get; set; }
         [ForeignKey("item_id")]
         public Item_Entity Items { get; set; }
         public string source_type { get; set; }
         public string source_no { get; set; }
         public decimal store_price { get; set; } =0;
         public DateTime? entry_date { get; set; }
		 public string details { get; set; }
	}
}
