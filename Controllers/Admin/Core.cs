using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyCompany.Domain;
using System.Text.Json;

namespace MyCompany.Controllers.Admin
{
    [Authorize(Roles = "admin")] //может только админ
    public partial class AdminController : Controller
    {
        private readonly DataManager _dataManager;
        private readonly IWebHostEnvironment _hostingEnvironment; //чтобы сохранить картинку в wwwroot
        private readonly ILogger<AdminController> _logger;

        public AdminController(DataManager dataManager, IWebHostEnvironment hostingEnvironment, ILogger<AdminController> logger) 
        {
            _dataManager = dataManager; //di
            _hostingEnvironment = hostingEnvironment; //di
            _logger = logger; //di
        }

        public async Task<ActionResult> Index()
        {
            ViewBag.ServiceCategories = await _dataManager.ServiceCaregories.GetServiceCategoriesAsync();
            ViewBag.Services = await _dataManager.Services.GetServicesAsync();
            return View();
        }

        //сохранение картинки в wwwroot
        public async Task<string> SaveImg(IFormFile img)
        {
            string path = Path.Combine(_hostingEnvironment.WebRootPath, "img/", img.FileName);
            await using FileStream stream = new FileStream(path, FileMode.Create);
            await img.CopyToAsync(stream);

            return path;
        }

        //сохранение картинки для tinyMCE
        public async Task<string> SaveEditorImg()
        {
            IFormFile img = Request.Form.Files[0]; //картинка одна поэтому 0
            await SaveImg(img);

            return JsonSerializer.Serialize(new { location = Path.Combine("/img/", img.FileName) }); //по документации tinyMCE так
        }
    }
}
