using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTos.WishListModuleDTos
{
    public class WishListPropertyDTo
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public int? Rooms { get; set; }
        public decimal Area { get; set; }
        public string MainImage { get; set; } = default!;
        public string PublisherEmail { get; set; } = default!;
    }
}
