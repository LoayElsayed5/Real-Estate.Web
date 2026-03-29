//using Microsoft.AspNetCore.Mvc;
//using ServicesAbstracion;
//using Shared.DTos.WishListModuleDTos;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Presentation.Controllers
//{
//    public class WishListController(IServiceManger _serviceManger) : ApiBaseController
//    {
//        [HttpGet]
//        public async Task<ActionResult<UserWishListDTo>> GetWishList(string key)
//        {
//            return Ok(await _serviceManger.WishListService.GetWishListAsync(key));
//        }

//        [HttpPost]
//        public async Task<ActionResult<UserWishListDTo>> CreateOrUpdateWishList(UserWishListDTo listDTo)
//        {
//            return Ok(await _serviceManger.WishListService.CreateOrUpdateWishListAsync(listDTo));
//        }

//        [HttpDelete("{key}")]
//        public async Task<ActionResult<bool>> DeleteWishList(string key)
//        {
//            return Ok(await _serviceManger.WishListService.DeleteWishListAsync(key));
//        }
//    }
//}
