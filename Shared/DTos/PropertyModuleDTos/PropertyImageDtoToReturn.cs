using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTos.PropertyModuleDTos
{
    public class PropertyImageDtoToReturn
    {

        public string MainImage { get; set; } = default!;
        public ICollection<string> AdditionalImage { get; set; } = [];
    }
}
