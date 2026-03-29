using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstracion.Attachment
{
    public interface IAttachmentService
    {
        string? Upload(IFormFile File, string FolderName);
        bool Delete(string filePath);
    }
}
