using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public sealed class PropertyPlanNotFoundException(int id) : NotFoundException($"Property Plan With This Id : {id} Is Not Found")
    {
    }
}
