using AutoMapper;
using DomainLayer.Models.PropertyModule;
using Microsoft.Extensions.Configuration;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class PropertyImageUrlResolver
    : ITypeConverter<PropertyImage, PropertyImageDtoToReturn>
    {
        private readonly string _baseUrl;

        public PropertyImageUrlResolver(IConfiguration config)
        {
            _baseUrl = $"{config["Urls:BaseUrl"]}Files/Images/";
        }

        public PropertyImageDtoToReturn Convert(PropertyImage source, PropertyImageDtoToReturn destination, ResolutionContext context)
        {
            return new PropertyImageDtoToReturn
            {
                MainImage = string.IsNullOrWhiteSpace(source.MainImage) ? string.Empty : _baseUrl + source.MainImage,
                AdditionalImage = source.AdditionalImage == null
                                    ? new List<string>()
                                    : source.AdditionalImage.Select(img => _baseUrl + img).ToList()
            };
        }
    }
}