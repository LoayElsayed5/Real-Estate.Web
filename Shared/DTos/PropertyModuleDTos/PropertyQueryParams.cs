using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTos.PropertyModuleDTos
{
    public class PropertyQueryParams
    {
        public string? search { get; set; }
        public decimal? minPrice { get; set; }
        public decimal? maxPrice { get; set; }
        public decimal? minArea { get; set; }
        public decimal? maxArea { get; set; }

        public decimal? downPayment { get; set; }
        //public int? InstallmentYears { get; set; }
        public decimal? monthlyPayment { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PropertyTypeDTo? PropertyTypeDTo { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public FinishTypeDTo? FinishTypeDTo { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OperationTypeDTo? OperationTypeDTo { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentOptionDTo? PaymentOptionDTo { get; set; }
        //[JsonConverter(typeof(JsonStringEnumConverter))]
        //public PublishStatusDTo? PublishStatusDTo { get; set; }


    }
}
