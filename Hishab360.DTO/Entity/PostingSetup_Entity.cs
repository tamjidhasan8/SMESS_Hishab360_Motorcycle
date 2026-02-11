/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class PostingSetup_Entity
    {
		 public int id { get; set; }
		 public string posting_type { get; set; }
		 public int? debit_account_id { get; set; }
		
		 [ForeignKey("debit_account_id")]
		 public FinancialAccount_Entity FinancialAccount { get; set; }
		 public int? credit_account_id { get; set; }
		
		 [ForeignKey("credit_account_id")]
		 public FinancialAccount_Entity FinancialAccount1 { get; set; }
		 public string notes { get; set; }
    }
}
