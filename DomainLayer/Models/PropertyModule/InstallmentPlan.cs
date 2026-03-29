using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.PropertyModule
{
    public class InstallmentPlan :BaseEntity<int>
    {
        //FK
        public int PropertyId { get; set; }
        public Property Property { get; set; }

        public decimal DownPayment { get; set; }

        public int InstallmentYears { get; set; }

        public decimal MonthlyPayment { get; set; }

        public decimal? FinalPayment { get; set; }
    }
}
