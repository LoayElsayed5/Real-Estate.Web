using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public sealed class WishListNotFoundException(string key) : NotFoundException($"WishList With Id = {key} Is Not Found ")
    {
    }
}
