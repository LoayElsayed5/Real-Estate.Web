using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstracion;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize]
    public class PropertiesController(IServiceManger _serviceManger) : ApiBaseController
    {
        [HttpGet("My Own Properties")]
        public async Task<ActionResult<IEnumerable<PropertiesDToToReturn>>> GetMyOwnProperties()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email)!;
            return Ok(await _serviceManger.PropertyService.GetMyOwnProperties(Email));
        }

        [HttpGet("Get All Approved Properties")]
        public async Task<ActionResult<IEnumerable<PropertiesDToToReturn>>> GetAlProperties([FromQuery] PropertyQueryParams P)
        {
            return Ok(await _serviceManger.PropertyService.GetAllApprovedPropertiesAsync(P));
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<PropertiesDToToReturn>> GetPropertyById(int id)
        {
            return Ok(await _serviceManger.PropertyService.GetPropertyByIdAsync(id));
        }


        [HttpPost]
        public async Task<ActionResult<int>> AddProperty([FromForm] PropertyAddedDTO propertyAddedDTO)
        {
            var email = User.FindFirstValue(ClaimTypes.Email)!;
            return Ok(await _serviceManger.PropertyService.AddPropertyAsync(propertyAddedDTO, email));
        }
        [HttpPost("Plans")]
        public async Task<ActionResult<int>> AddPlansForProperty(int propertyid, ICollection<InstallmentPlanDTo> plans)
        {
            return Ok(await _serviceManger.PropertyService.AddPlansForPropertyAsync(propertyid, plans));
        }
        [Authorize]
        [HttpPut("Update Property")]
        public async Task<ActionResult<int>> UpdateProperty(int id, [FromForm] PropertyUpdateDTO DTO)
        {
            var email = User.FindFirstValue(ClaimTypes.Email)!;

            return Ok(await _serviceManger.PropertyService.UpdatePropertyAsync(id, DTO, email));
        }


        [HttpPut("Update Property PLan")]
        public async Task<ActionResult<int>> UpdatePropertyPlan(int id, UPdateInstallmentPlanDTo planDTo)
        {
            return Ok(await _serviceManger.PropertyService.UpdatePlansForPropertyAsync(id, planDTo));
        }

        [HttpGet("Get All Plans For Property")]
        public async Task<ActionResult<IEnumerable<InstallmentPlanDToToReturn>>> GetAllPlansForProperty(int id)
        {
            return Ok(await _serviceManger.PropertyService.GetAllInstallmentPlanAsync(id));
        }

    }
}
