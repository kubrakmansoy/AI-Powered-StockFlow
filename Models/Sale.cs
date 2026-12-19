using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AI_Powered_StockFlow.Models
{
    public class Sale
    {
        public int SaleID { get; set; }
        public System.DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
