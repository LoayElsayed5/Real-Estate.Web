using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTos.PropertyModuleDTos
{
    public class InstallmentPlanDToToReturn
    {
        public int PropertyId { get; set; }
        public decimal DownPayment { get; set; }
        public int InstallmentYears { get; set; }
        public decimal MonthlyPayment { get; set; }
        public decimal? FinalPayment { get; set; }
    }
}
