using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstracion.IdentityAbstracions
{
    public interface ISuperAdminService
    {
        Task<IEnumerable<PropertiesDToToReturn>> GetAllPendingProperties();
        Task<int> ApprovedOrRejectedProperty(int id,bool Acceptance);
    }
}
