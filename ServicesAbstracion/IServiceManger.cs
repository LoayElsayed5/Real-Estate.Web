using ServicesAbstracion.IdentityAbstracions;
using ServicesAbstracion.PropertyAbstractions;
using ServicesAbstracion.WishListAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstracion
{
    public interface IServiceManger
    {
        IPropertyService PropertyService { get; }
        IAuthenticationService AuthenticationService { get; }
        ISuperAdminService SuperAdminService { get; }
        //IWishListService WishListService { get; }
    }
}
