using DomainLayer.Models.PropertyModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications.PropertySpecifications
{
    class PropertyWithImagesSpecification : BaseSpecifications<Property, int>
    {
        public PropertyWithImagesSpecification(int id) : base(P => P.Id == id)
        {
            AddInclude(P=>P.Images);
            //AddInclude(P=>P.location);
        }
    }
}
