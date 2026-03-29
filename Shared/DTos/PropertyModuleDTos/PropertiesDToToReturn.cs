using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTos.PropertyModuleDTos
{
    public class PropertiesDToToReturn
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string propertyType { get; set; }
        public PropertyImageDtoToReturn Images { get; set; } = default!;
        public LocationPropertyDTo location { get; set; } = default!;
        //Room is nullable because It could be an office or land etc    
        public int? Rooms { get; set; }
        public decimal Area { get; set; }
        public string finishType { get; set; }
        public string operationType { get; set; }
        public string publishStatus { get; set; }

        public string paymentOptipon { get; set; }


        public ICollection<InstallmentPlanDToToReturn>? installmentPlans { get; set; } = [];

        public decimal? PriceInCashSale { get; set; }
        public decimal? PriceInRent { get; set; }
    }
}
