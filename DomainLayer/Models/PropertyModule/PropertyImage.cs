using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.PropertyModule
{
    public class PropertyImage :BaseEntity<int>
    {
        public int PropertyId { get; set; }
        public Property property { get; set; }= default!;

        public string MainImage { get; set; } = default!;
        public ICollection<string> AdditionalImage { get; set; } = [];
    }
}
