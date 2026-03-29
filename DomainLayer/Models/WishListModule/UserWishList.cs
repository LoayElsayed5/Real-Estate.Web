using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.WishListModule
{
    public class UserWishList
    {
        public string Id { get; set; }  // Guid : Created From Client : Frontend
        public ICollection<WishListProperty> Properties { get; set; }
    }
}
