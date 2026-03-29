using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.WishListModule;
using ServicesAbstracion.WishListAbstraction;
using Shared.DTos.WishListModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.WishListServices
{
    public class WishListService(IWishListRepository _wishListRepository, IMapper _mapper) : IWishListService
    {
        public async Task<UserWishListDTo> CreateOrUpdateWishListAsync(UserWishListDTo userWishlist)
        {
            var UserWishList = _mapper.Map<UserWishListDTo, UserWishList>(userWishlist);
            var flag = _wishListRepository.CreateOrUpdateWishListAsync(UserWishList);
            if (flag is not null)
            {
                return await GetWishListAsync(userWishlist.Id);
            }
            else
                throw new Exception("Can Not Update Or Create WishList Now , Try Again Later");
        }

        public async Task<bool> DeleteWishListAsync(string key) => await _wishListRepository.DeleteWishListAsync(key);


        public async Task<UserWishListDTo> GetWishListAsync(string key)
        {
            var UserWish = await _wishListRepository.GetWishListAsync(key);
            if (UserWish is not null)
                return _mapper.Map<UserWishList, UserWishListDTo>(UserWish);
            else
                throw new WishListNotFoundException(key);

        }
    }
}
