/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class FinancialAccount_Entity
    {
		 public int id { get; set; }
		 public string account_name { get; set; }
		 public string account_type { get; set; }
		 public DateTime? opening_date { get; set; }
		 public decimal balance { get; set; }
		 public string currency { get; set; }
		 public string notes { get; set; }
    }
}
