using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Classes
{
    class Bill
    {
        //class TransactionClass

        //public int TransactionID { get; set; }
        //public string TransactionType { get; set; }
        //public string SysUser { get; set; }
        //public DateTime TransactioDate { get; set; }
        //public decimal GrandTotal { get; set; }
        //public DataTable TransactionDetails { get; set; }


        public int BillID { get; set; }
        public string EmployeeID { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public DataTable billDetails { get; set; }
    }
    class billDetalis
    {
        ////public class TransactionDetails
        // public int TransactionID { get; set; }
        //     public int ProductID { get; set; }
        //    public decimal Rate { get; set; }
        //    public decimal Quantity { get; set; }
        //    public decimal Total { get; set; }
        public int BillIDID { get; set; }
        public int ProductID { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }


    }
}
