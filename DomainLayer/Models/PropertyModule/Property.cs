using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.PropertyModule
{
    public class Property : BaseEntity<int>
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public PropertyType propertyType { get; set; }
        public PropertyImage Images { get; set; } = default!;
        public LocationProperty location { get; set; } = default!;
        //Room is nullable because It could be an office or land etc    
        public int? Rooms { get; set; }
        public decimal Area { get; set; }
        public FinishType finishType { get; set; }
        public OperationType operationType { get; set; }
        public PublishStatus publishStatus { get; set; }
        public string PublisherEmail { get; set; } = default!;

        public PaymentOption paymentOptipon { get; set; }


        public ICollection<InstallmentPlan>? installmentPlans { get; set; } = [];

        public decimal? PriceInCashSale { get; set; }
        public decimal? PriceInRent { get; set; }

    }
}
