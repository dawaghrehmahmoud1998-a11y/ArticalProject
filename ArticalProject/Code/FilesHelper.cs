//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Code;
namespace ArticalProject.Code
{
    public class FilesHelper
    {
        private readonly IWebHostEnvironment webHost;
        public FilesHelper(IWebHostEnvironment webHost)
        {
            this.webHost = webHost;
        }

        //Upload Files

        public string uploadFile(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                return string.Empty;
            }

            var fileDir = Path.Combine(webHost.WebRootPath, folder);

            Directory.CreateDirectory(fileDir);

            var fileName = Guid.NewGuid() + "-" + Path.GetFileName(file.FileName);

            var filePath = Path.Combine(fileDir, fileName);

            using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }

            return fileName;
        }
        //public string uploadFile(IFormFile file,string folder)
        //{
        //    if (file !=null)
        //    {
        //        var fileDir = Path.Combine(webHost.ContentRootPath, folder);
        //        var fileName = Guid.NewGuid() + "-" + file.FileName;
        //        var filePath = Path.Combine(fileDir, fileName);
        //        using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
        //        {
        //            file.CopyTo(fileStream);
        //            return fileName;
        //        };
        //    }
        //    else
        //    {
        //        return string.Empty;
        //    }
        //}
    }
}
