using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.PropertyModule
{
    public enum PropertyType
    {
        //Residential
        Apartment = 1,
        Villa = 2,
        OneStoryVilla = 3,
        Twinhouse = 4,
        Townhouse = 5,
        Duplex = 6,
        Penthouse = 7,
        Chalet = 8,
        Studio = 9,
        ServicedStudio = 10,
        ServicedApartment = 11,
        BrandedApartment = 12,
        BrandedVilla = 13,
        LuxuryApartment = 14,
        UltraLuxuryApartment = 15,
        UltraLuxuryVilla = 16,
        Loft = 17,
        Cabin = 18,

        //Commercial
        Office = 30,
        Clinic = 31,
        Retail = 32,
        Pharmacy = 33,

        //Land & Others
        Land = 50,
        Building = 51,
        Warehouse = 52,
        Garage = 53
    }

}
