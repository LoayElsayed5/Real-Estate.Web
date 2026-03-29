using DomainLayer.Models.WishListModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contracts
{
    public interface IWishListRepository
    {
        Task<UserWishList?> GetWishListAsync(string key);
        Task<UserWishList?> CreateOrUpdateWishListAsync(UserWishList wishList, TimeSpan? TimeToLive = null);
        Task<bool> DeleteWishListAsync(string id);
    }
}
