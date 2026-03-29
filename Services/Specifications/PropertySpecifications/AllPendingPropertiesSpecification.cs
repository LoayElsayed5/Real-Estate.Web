using DomainLayer.Models.PropertyModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications.PropertySpecifications
{
    class AllPendingPropertiesSpecification : BaseSpecifications<Property, int>
    {
        public AllPendingPropertiesSpecification() : base(P=>P.publishStatus == PublishStatus.Pending)
        {
            AddInclude(P => P.Images);
            AddInclude(P => P.installmentPlans);
        }
    }
}
