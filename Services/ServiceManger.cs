using ServicesAbstracion;
using ServicesAbstracion.IdentityAbstracions;
using ServicesAbstracion.PropertyAbstractions;
using ServicesAbstracion.WishListAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManger(Func<IPropertyService> PropertyFactory,
        Func<IAuthenticationService> AuthenticationFactory,
        Func<ISuperAdminService> SuperAdminFactory) : IServiceManger
    {
        public IPropertyService PropertyService => PropertyFactory.Invoke();

        public IAuthenticationService AuthenticationService => AuthenticationFactory.Invoke();

        public ISuperAdminService SuperAdminService => SuperAdminFactory.Invoke();

        //public IWishListService WishListService => WishListFactory.Invoke();
    }
}
