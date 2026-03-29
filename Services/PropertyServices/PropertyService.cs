using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.PropertyModule;
using Microsoft.EntityFrameworkCore;
using Services.Specifications.PropertySpecifications;
using ServicesAbstracion.Attachment;
using ServicesAbstracion.PropertyAbstractions;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.PropertyServices
{
    public class PropertyService(IUnitOfWork _unitOfWork, IMapper _mapper, IAttachmentService _attachmentService) : IPropertyService
    {

        public async Task<int> AddPropertyAsync(PropertyAddedDTO propertyAddedDTO,string Email)
        {
            var MainImageName = _attachmentService.Upload(propertyAddedDTO.Images.MainImage, "Images");
            var additionalImages = new List<string>();
            foreach (var img in propertyAddedDTO.Images.AdditionalImage)
            {
                var imagename = _attachmentService.Upload(img, "Images");
                if (imagename != null)
                    additionalImages.Add(imagename);
            }

            var property = _mapper.Map<Property>(propertyAddedDTO);



            property.Images = new PropertyImage()
            {
                MainImage = MainImageName!,
                AdditionalImage = additionalImages
            };

            property.publishStatus = (PublishStatus)1;
            property.PublisherEmail= Email;

            await _unitOfWork.GetRepository<Property, int>().AddAsync(property);
            return await _unitOfWork.SaveChangesAsync();

        }

        
        public async Task<int> AddPlansForPropertyAsync(int PropertyId, ICollection<InstallmentPlanDTo> plans)
        {
            var property = await _unitOfWork.GetRepository<Property, int>().GetByIdAsync(PropertyId);
            if (property == null) throw new PropertyNotFoundException(PropertyId);

            var Plans = _mapper.Map<ICollection<InstallmentPlan>>(plans);

            foreach (var plan in Plans)
            {
                plan.PropertyId = PropertyId;

                await _unitOfWork.GetRepository<InstallmentPlan, int>().AddAsync(plan);
                //property.installmentPlans!.Add(plan);
            }
            return await _unitOfWork.SaveChangesAsync();
        }


        public async Task<int> UpdatePropertyAsync(int PropertyId, PropertyUpdateDTO updateDTO,string Email)
        {

            var Spec = new PropertyWithImagesSpecification(PropertyId);

            var property = await _unitOfWork.GetRepository<Property, int>().GetByIdAsync(Spec);
            

            if (property == null) throw new PropertyNotFoundException(PropertyId);

            _mapper.Map(updateDTO, property);
            property.PublisherEmail = Email;
            property.publishStatus = (PublishStatus)1;
            if (updateDTO.Images?.MainImage != null)
            {
                var mainiamgename = _attachmentService.Upload(updateDTO.Images.MainImage, "Images");
                property.Images.MainImage = mainiamgename!;
            }
            if (updateDTO.Images?.AdditionalImage != null && updateDTO.Images.AdditionalImage.Any())
            {
                var additionalImages = new List<string>();
                foreach (var img in updateDTO.Images.AdditionalImage)
                {
                    var imgName = _attachmentService.Upload(img, "Images");
                    if (imgName != null)
                        additionalImages.Add(imgName);
                }
                property.Images.AdditionalImage = additionalImages;
            }

            return await _unitOfWork.SaveChangesAsync();


        }


        public async Task<int> UpdatePlansForPropertyAsync(int PlanId, UPdateInstallmentPlanDTo? UpdatedPlan)
        {

            var PropertyPlan =await _unitOfWork.GetRepository<InstallmentPlan,int>().GetByIdAsync(PlanId);
            if(PropertyPlan == null) throw new PropertyPlanNotFoundException(PlanId);

            if (UpdatedPlan.DownPayment.HasValue)
                PropertyPlan.DownPayment = UpdatedPlan.DownPayment.Value;

            if (UpdatedPlan.InstallmentYears.HasValue)
                PropertyPlan.InstallmentYears = UpdatedPlan.InstallmentYears.Value;

            if (UpdatedPlan.MonthlyPayment.HasValue)
                PropertyPlan.MonthlyPayment = UpdatedPlan.MonthlyPayment.Value;

            if (UpdatedPlan.FinalPayment.HasValue)
                PropertyPlan.FinalPayment = UpdatedPlan.FinalPayment.Value;


            //_mapper.Map(UpdatedPlan,PropertyPlan);
            return await _unitOfWork.SaveChangesAsync();
        }


        public async Task<IEnumerable<InstallmentPlanDToToReturn>> GetAllInstallmentPlanAsync(int PropertyId)
        {
            var spec = new PropertyWithPlansSpecification(PropertyId);
            var Prop =await _unitOfWork.GetRepository<Property,int>().GetByIdAsync(spec);

            if (Prop == null) throw new PropertyNotFoundException(PropertyId);

            if (!Prop.installmentPlans.Any() || Prop.installmentPlans == null)
                throw new NoInstallmentPlansFoundExceptionForThisProperty(PropertyId);

            var result = _mapper.Map<IEnumerable<InstallmentPlanDToToReturn>>(Prop.installmentPlans);

            return result;

        }

        public async Task<IEnumerable<PropertiesDToToReturn>> GetAllPropertiesAsync(PropertyQueryParams P, PublishStatusDTo publishStatus)
        {
            var spec = new FullPropertySpecification(P,publishStatus);
            var Props=await _unitOfWork.GetRepository<Property,int>().GetAllAsync(spec);
           var Result = _mapper.Map<IEnumerable<PropertiesDToToReturn>>(Props);
            return Result;
        }


        public async Task<PropertiesDToToReturn> GetPropertyByIdAsync(int PropertyId)
        {
            var spec = new FullPropertySpecification(PropertyId);
            var Prop =await _unitOfWork.GetRepository<Property, int>().GetByIdAsync(spec);
            if(Prop == null) throw new PropertyNotFoundException(PropertyId);
            var Result = _mapper.Map<PropertiesDToToReturn>(Prop);
            return Result;

        }

        public async Task<IEnumerable<PropertiesDToToReturn>> GetAllApprovedPropertiesAsync(PropertyQueryParams P)
        {
            var spec = new FullApprovedPropertiesSpecification(P);
            var Props = await _unitOfWork.GetRepository<Property, int>().GetAllAsync(spec);
            var Result = _mapper.Map<IEnumerable<PropertiesDToToReturn>>(Props);
            return Result;
        }

        public async Task<IEnumerable<PropertiesDToToReturn>> GetMyOwnProperties(string Email)
        {
            var spec =new FullPropertySpecification(Email);
            var Props =await _unitOfWork.GetRepository<Property,int>().GetAllAsync(spec);
            var Result = _mapper.Map<IEnumerable<PropertiesDToToReturn>>(Props);
            return Result;
        }
    }


}
