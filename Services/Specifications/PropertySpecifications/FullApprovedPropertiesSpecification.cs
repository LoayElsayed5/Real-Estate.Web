using DomainLayer.Models.PropertyModule;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications.PropertySpecifications
{
    class FullApprovedPropertiesSpecification : BaseSpecifications<Property, int>
    {
        public FullApprovedPropertiesSpecification(PropertyQueryParams property) :
            base(P => (!property.PropertyTypeDTo.HasValue || P.propertyType == (PropertyType)property.PropertyTypeDTo.Value)
            && (!property.FinishTypeDTo.HasValue || P.finishType == (FinishType)property.FinishTypeDTo.Value)
            && (!property.OperationTypeDTo.HasValue || P.operationType == (OperationType)property.OperationTypeDTo.Value)
            //&& (!property.PaymentOptionDTo.HasValue || P.paymentOptipon == (PaymentOption)property.PaymentOptionDTo.Value)
            && (string.IsNullOrWhiteSpace(property.search) || P.Title.ToLower().Contains(property.search.ToLower()))
            && (P.publishStatus == PublishStatus.Approved )
            && (!property.minPrice.HasValue || P.PriceInCashSale >= property.minPrice.Value)
            && (!property.maxPrice.HasValue || P.PriceInCashSale <= property.maxPrice.Value)
            && (!property.minArea.HasValue || P.Area >= property.minArea.Value)
            && (!property.maxArea.HasValue || P.Area <= property.maxArea.Value)


             && (
            // Cash → Cash + Both
            (property.PaymentOptionDTo == PaymentOptionDTo.Cash
                ? (P.paymentOptipon == PaymentOption.Cash || P.paymentOptipon == PaymentOption.Both)

            // Installment → Installment + Both
            : property.PaymentOptionDTo == PaymentOptionDTo.Installments
                ? (P.paymentOptipon == PaymentOption.Installments || P.paymentOptipon == PaymentOption.Both)

            // cash + installment + both
            : property.PaymentOptionDTo == PaymentOptionDTo.Both
                ? (P.paymentOptipon == PaymentOption.Cash || P.paymentOptipon == PaymentOption.Installments || P.paymentOptipon == PaymentOption.Both)

            : true)
        )
        && ((property.PaymentOptionDTo == PaymentOptionDTo.Installments || !property.PaymentOptionDTo.HasValue)
            ? (
                (!property.downPayment.HasValue || P.installmentPlans.Any(i => i.DownPayment <= property.downPayment.Value))
                && (!property.monthlyPayment.HasValue || P.installmentPlans.Any(i => i.MonthlyPayment <= property.monthlyPayment.Value))
              )
            : true)

            )
        {
            AddInclude(P => P.installmentPlans);
            AddInclude(P => P.Images);
        }
    }
}
