using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hishab360.DTO.Entity
{
    public class MedicineName_Entity
    {
        public int id { get; set; }
        public string medicine_name { get; set; }
        public string generic_name { get; set; }
        public string company_name { get; set; }
        public string remarks { get; set; }
    }
}
