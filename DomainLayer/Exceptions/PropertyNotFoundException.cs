using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public sealed class PropertyNotFoundException(int id):NotFoundException($"Property With Id : {id} Is Not Found")
    {
    }
}
