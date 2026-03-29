using DomainLayer.Models.PropertyModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications.PropertySpecifications
{
     class PropertyWithPlansSpecification : BaseSpecifications<Property, int>
    {
        public PropertyWithPlansSpecification(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.installmentPlans);
            //AddInclude(P=>P.location);
        }
    }
}
