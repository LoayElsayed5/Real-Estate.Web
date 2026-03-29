using Microsoft.AspNetCore.Http;
using ServicesAbstracion.Attachment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Attachment
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string _webRootPath;
        List<string> AllowedExtensions = [".jpg", ".jpeg", ".png"];
        const int MaxSize = 2_097_152;

        public AttachmentService(string webRootPath)
        {
            _webRootPath = webRootPath;
        }
        public string? Upload(IFormFile File, string FolderName)
        {
            // 1- check Extension
            var extension = Path.GetExtension(File.FileName);
            if (!AllowedExtensions.Contains(extension)) return null;
            // 2- check Size
            if (File.Length == 0 || File.Length > MaxSize)
                return null;
            // 3-  Get Located Folder path
            //var FolderPath = $"{Directory. GetCurrentDirectory()}\\wwwroot\\Files\\{FolderName}";
            var FolderPath = Path.Combine(_webRootPath, "Files", FolderName);

            // 4.Make Attachment Name Unique -- GUID
            var fileName = $"{Guid.NewGuid()}_{File.FileName}";

            // 5.Get File Path
            var filePath = Path.Combine(FolderPath, fileName); // File Location

            // 6.Create File Stream To Copy File[Unmanaged]
            using FileStream fs = new FileStream(filePath, FileMode.Create);

            // 7.Use Stream To Copy File
            File.CopyTo(fs);
            // 8.Return FileName To Store In Database
            return fileName;
        }

        public bool Delete(string filePath)
        {

            if (!File.Exists(filePath)) return false;
            else
            {
                File.Delete(filePath);
                return true;
            }
        }
    }
}
