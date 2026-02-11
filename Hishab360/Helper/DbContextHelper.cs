using Hishab360.DTO.Entity;
using Hishab360.Web.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hishab360.Helper
{
    public class DbContextHelper
    {
        private readonly ApplicationDbContext _context;

        public DbContextHelper(ApplicationDbContext context)
        {
            _context = context;
        }

        
    }

}
