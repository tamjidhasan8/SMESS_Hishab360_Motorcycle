/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class MoneyTransfer_Entity
    {
		 public int id { get; set; }
		 public string transaction_type { get; set; } //e.g., Transfer Bank to Cash,Transfer Cash to Bank, Deposit to Bank,Deposit to Cash, Withdrawal from Bank,Withdrawal from Cash
         public string bank { get; set; }
         public string branch { get; set; }
         public string ac_no { get; set; }
         public DateTime? transaction_date { get; set; }

		 [DisplayFormat(DataFormatString = "{0:F3}", ApplyFormatInEditMode = true)]
		 public decimal? total_amount { get; set; }
		 public string notes { get; set; }
    }
}
