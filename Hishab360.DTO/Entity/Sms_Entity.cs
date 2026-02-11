/* Automatic Genareted Class by Tamjid AI */
using System;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hishab360.DTO.Entity
{
    public class Sms_Entity
    {
        [Key]
        public int id { get; set; }

        // ====== Configuration Fields ======
        [MaxLength(250)]
        public string message { get; set; }

        public string type { get; set; }

        public string status { get; set; }

        public int duration { get; set; }

        // ====== Subscription Fields ======
        public int recharge_sms { get; set; }

        public int total_sent_sms { get; set; }

        public int total_package_sms { get; set; }

        public int available_sms { get; set; }

        // ====== Details Fields ======
        public string sender_number { get; set; }

        public string receiver_number { get; set; }

        public string reference_no { get; set; }

        public DateTime? sent_date_time { get; set; }
    }
}
