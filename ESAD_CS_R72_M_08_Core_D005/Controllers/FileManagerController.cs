using Microsoft.AspNetCore.Mvc;

namespace ESAD_CS_R72_M_08_Core_D005.Controllers
{
    public class FileManagerController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public FileManagerController(IWebHostEnvironment _env)
        {
            this._env = _env;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> UploadImage(IFormFile inputFile)
        {
            string msg = "";
            if (inputFile.Length > 2 * 1024 * 1024)
            {
                msg = "File can not be exceed 2 MB";
                TempData["msg"] = msg;
                return RedirectToAction("Index");
            }
            string ext = Path.GetExtension(inputFile.FileName);
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                msg = "Image file is not valid format. (only excepted JPG, JPEG, PNG)";
                TempData["msg"] = msg;
                return RedirectToAction("Index");
            }
            string folder = _env.WebRootPath;
            string fileName = Path.GetFileNameWithoutExtension(inputFile.FileName);
            string filePath = folder + "/Images/" + fileName + "-" + DateTime.Now.Ticks.ToString()+ ext;
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await inputFile.CopyToAsync(stream);
                msg = $"Successfully uploaded Image {fileName}";
            }
            TempData["msg"] = msg;
            return RedirectToAction("Index");
        }
    }
}
