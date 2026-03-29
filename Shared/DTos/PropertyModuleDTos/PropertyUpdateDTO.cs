using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTos.PropertyModuleDTos
{
    public class PropertyUpdateDTO
    {
        public string? Title { get; set; } = default!;
        public string? Description { get; set; } = default!;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PropertyTypeDTo? propertyType { get; set; }
        public PropertyImageDTo? Images { get; set; } = default!;

        //Location
        public LocationPropertyDTo? location { get; set; } = default!;

        public int? Rooms { get; set; }
        public decimal? Area { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public FinishTypeDTo? finishType { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OperationTypeDTo? operationType { get; set; }


        //public string? PublisherEmail { get; set; } = default!;



        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentOptionDTo? paymentOptipon { get; set; }

        public decimal? PriceInCashSale { get; set; }
        public decimal? PriceInRent { get; set; }
    }
}
