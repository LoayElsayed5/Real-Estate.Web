using AutoMapper;
using DomainLayer.Models.PropertyModule;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class PropertyProfile : Profile
    {
        public PropertyProfile()
        {
            CreateMap<PropertyAddedDTO, Property>();

            CreateMap<InstallmentPlanDTo, InstallmentPlan>().ReverseMap();

            CreateMap<LocationPropertyDTo, LocationProperty>().ReverseMap();

            CreateMap<PropertyImageDTo, PropertyImage>().ReverseMap();

            CreateMap<PropertyUpdateDTO, Property>()
                    .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UPdateInstallmentPlanDTo, InstallmentPlan>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<InstallmentPlan, InstallmentPlanDToToReturn>().ReverseMap();

            CreateMap<Property, PropertiesDToToReturn>();


            CreateMap<PropertyImage, PropertyImageDtoToReturn>()
                       .ConvertUsing<PropertyImageUrlResolver>();

        }

    }
}
