/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class Item_Entity
    {
		 public int id { get; set; }
		 public string name { get; set; }
		 public string category { get; set; }
		 public string description { get; set; }
         public string unit_of_measure { get; set; }
		 public decimal stock_quantity { get; set; }
		 public decimal reorder_point { get; set; }
    }
}
