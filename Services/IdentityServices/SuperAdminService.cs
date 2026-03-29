using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.PropertyModule;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Services.Specifications.PropertySpecifications;
using ServicesAbstracion.IdentityAbstracions;
using Shared.DTos.PropertyModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Property = DomainLayer.Models.PropertyModule.Property;

namespace Services.IdentityServices
{
    public class SuperAdminService(IUnitOfWork _unitOfWork, IMapper _mapper) : ISuperAdminService
    {
        public async Task<int> ApprovedOrRejectedProperty(int id, bool Acceptance)
        {
            var property = await _unitOfWork.GetRepository<Property, int>().GetByIdAsync(id);
            if (property == null) throw new PropertyNotFoundException(id);
            string subject;
            string body;

            if (Acceptance)
            {
                property.publishStatus = PublishStatus.Approved;

                subject = "🎉 Property Approved!";
                body = $@"
Dear User,

We’re pleased to inform you that your property titled **“{property.Title}”** has been **approved** and is now visible to users on our platform.

Thank you for submitting your property, and we wish you success in your listing!

Best regards,
The Real Estate Team
";
            }
            else
            {
                property.publishStatus = PublishStatus.Rejected;

                subject = "⚠️ Property Rejected";
                body = $@"
Dear User,

We’ve reviewed your property titled **“{property.Title}”**, and unfortunately, it did not meet our publishing requirements.

Please review your listing details and ensure all information and images are clear and accurate.  
You can make adjustments and resubmit your property anytime.

Best regards,  
The Real Estate Team
";
            }

            var result = await _unitOfWork.SaveChangesAsync();
            await SendEmailAsync(property.PublisherEmail, subject, body);

            return result;
        }

        public async Task<IEnumerable<PropertiesDToToReturn>> GetAllPendingProperties()
        {
            var spec = new AllPendingPropertiesSpecification();
            var Properties = await _unitOfWork.GetRepository<Property, int>().GetAllAsync(spec);
            var Result = _mapper.Map<IEnumerable<PropertiesDToToReturn>>(Properties);
            return Result;
        }







        private async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("loayayad2017@gmail.com", "sljlycgqlkeqrxbi")
            };

            await client.SendMailAsync("loayayad2017@gmail.com", to, subject, body);
        }
    }
}
