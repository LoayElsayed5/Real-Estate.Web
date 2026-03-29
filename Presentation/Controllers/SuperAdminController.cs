using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstracion;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController(IServiceManger _serviceManger) : ApiBaseController
    {
        [HttpGet("Get All Properties")]
        public async Task<ActionResult<IEnumerable<PropertiesDToToReturn>>> GetAlProperties([FromQuery] PropertyQueryParams P, PublishStatusDTo publishStatus)
        {
            return Ok(await _serviceManger.PropertyService.GetAllPropertiesAsync(P, publishStatus));
        }
        [HttpGet("All Pending")]
        public async Task<ActionResult<PropertiesDToToReturn>> GetAllPending()
        {
            return Ok(await _serviceManger.SuperAdminService.GetAllPendingProperties());
        }

        [HttpPut]
        public async Task<ActionResult<int>> AcceptOrRejected(int id,bool Acceptance)
        {
            return Ok(await _serviceManger.SuperAdminService.ApprovedOrRejectedProperty(id, Acceptance));
        }

    }
}
