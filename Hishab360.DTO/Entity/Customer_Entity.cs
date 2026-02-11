/* Automatic Genareted Class by Istiak AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hishab360.DTO.Entity
{
    public class Customer_Entity
    {
		public int id { get; set; }
		public string customer_name { get; set; }
        public string father_name { get; set; }
        public string nid { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public string notes { get; set; }
        public decimal due_balance { get; set; } = 0;
    }
}
