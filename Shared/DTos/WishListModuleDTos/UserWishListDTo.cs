using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTos.WishListModuleDTos
{
    public class UserWishListDTo
    {
        public string Id { get; set; }  // Guid : Created From Client : Frontend
        public ICollection<WishListPropertyDTo> Properties { get; set; }
    }
}
