using DomainLayer.Contracts;
using DomainLayer.Models.WishListModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class WishListRepository(IConnectionMultiplexer connection) : IWishListRepository
    {
        private readonly IDatabase _database = connection.GetDatabase();
        public async Task<UserWishList?> CreateOrUpdateWishListAsync(UserWishList wishList, TimeSpan? TimeToLive = null)
        {
            var Jsonwishlist = JsonSerializer.Serialize(wishList);
            var CreatedOrUpdated = await _database.StringSetAsync(wishList.Id,Jsonwishlist,TimeToLive ?? TimeSpan.FromDays(30));
            if (CreatedOrUpdated)
                return await GetWishListAsync(wishList.Id);
            else
                return null;
        }

        public async Task<bool> DeleteWishListAsync(string id)=>await _database.KeyDeleteAsync(id);

        public async Task<UserWishList?> GetWishListAsync(string key)
        {
            var WishList =await _database.StringGetAsync(key);
            if (WishList.IsNullOrEmpty)
                return null;
            else
                return JsonSerializer.Deserialize<UserWishList>(WishList!);
        }
    }
}
