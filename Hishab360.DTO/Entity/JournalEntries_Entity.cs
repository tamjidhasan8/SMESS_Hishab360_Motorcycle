/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class JournalEntries_Entity
    {
		 public int id { get; set; }
		 public string description { get; set; }

		 [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		 public DateTime? posting_date { get; set; }
		 public string document_no { get; set; }
		 public string journal_type { get; set; }
		 public int? debit_account_id { get; set; }
		
		 [ForeignKey("debit_account_id")]
		 public FinancialAccount_Entity FinancialAccount { get; set; }
		 public decimal debit_amount { get; set; }
		 public int? credit_account_id { get; set; }

		 [ForeignKey("credit_account_id")]
		 public FinancialAccount_Entity FinancialAccount1 { get; set; }
		 public decimal credit_amount { get; set; }
		 public string notes { get; set; }
    }
}
