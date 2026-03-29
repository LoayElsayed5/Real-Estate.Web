using Shared.DTos.WishListModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstracion.WishListAbstraction
{
    public interface IWishListService
    {
        Task<UserWishListDTo> GetWishListAsync(string key);
        Task<UserWishListDTo> CreateOrUpdateWishListAsync(UserWishListDTo userWishlist);
        Task<bool> DeleteWishListAsync(string key);
    }
}
