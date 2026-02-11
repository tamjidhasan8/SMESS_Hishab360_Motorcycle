/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class CommissionAgent_Entity
    {
		 public int id { get; set; }
		 public string commissionAgent_name { get; set; }
		 public string contact_name { get; set; }
		 public string contact_email { get; set; }
		 public string contact_phone { get; set; }
		 public string address { get; set; }
		 public string website { get; set; }
		 public string notes { get; set; }
		 public decimal? commission_amount { get; set; }
    }
}
