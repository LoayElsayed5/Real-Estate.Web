using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstracion.PropertyAbstractions
{
    public interface IPropertyService
    {
        Task<int> AddPropertyAsync(PropertyAddedDTO propertyAddedDTO,string Email);
        Task<int> AddPlansForPropertyAsync(int PropertyId, ICollection<InstallmentPlanDTo> plans);

        Task<int> UpdatePropertyAsync(int PropertyId, PropertyUpdateDTO updateDTO, string Email);
        Task<int> UpdatePlansForPropertyAsync(int PlanId, UPdateInstallmentPlanDTo? UpdatedPlan);
        Task<IEnumerable<InstallmentPlanDToToReturn>> GetAllInstallmentPlanAsync(int PropertyId);

        Task<IEnumerable<PropertiesDToToReturn>> GetAllPropertiesAsync(PropertyQueryParams P,PublishStatusDTo publishStatus);

        
        Task<IEnumerable<PropertiesDToToReturn>> GetAllApprovedPropertiesAsync(PropertyQueryParams P);
        
        Task<IEnumerable<PropertiesDToToReturn>> GetMyOwnProperties(string Email);


        Task<PropertiesDToToReturn> GetPropertyByIdAsync(int PropertyId);
    }
}
