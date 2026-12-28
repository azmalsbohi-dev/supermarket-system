using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Classes
{
    class Sale
    {
        public string SalesID { get; set; }
        public DateTime SaleDate { get; set; }
        public int Qsold { get; set; }
        public int ProductID { get; set; }
        public int EmployeeID { get; set; }

        
    }
}
