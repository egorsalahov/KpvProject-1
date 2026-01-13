using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyCompany.Domain.Entities;

namespace MyCompany.Controllers.Admin
{
    public partial class AdminController
    {
        public async Task<IActionResult> ServicesEdit(int id)
        {
            //неизвсестный id - создаем новую категорию
            //известный id - изменяем существующую категорию
            Service? entity = id == default ? new Service() : await _dataManager.Services.GetServiceByIdAsync(id);

            //чтобы знать куда кидать услугу будет выпадающий список имеющихся категорий
            ViewBag.ServiceCategories = await _dataManager.ServiceCaregories.GetServiceCategoriesAsync();

            return View(entity);    
        }

        [HttpPost]
        public async Task<IActionResult> ServicesEdit(Service entity, IFormFile? titleImageFile)
        {
            //если в модели есть ошибка (не заполнили, например)
            if (!ModelState.IsValid)
            {
                ViewBag.ServiceCategories = await _dataManager.ServiceCaregories.GetServiceCategoriesAsync();
                return View(entity);
            }

            if(titleImageFile != null)
            {
                entity.Photo = titleImageFile.FileName;
                await SaveImg(titleImageFile);
            }

            await _dataManager.Services.SaveServiceAsync(entity);
            _logger.LogInformation($"Сохранили услугу с id {entity.Id}");

            return RedirectToAction("Index"); //на страницу админа
        }

        [HttpPost]
        public async Task<IActionResult> ServicesDelete(int id)
        {
            await _dataManager.Services.DeleteServiceAsync(id);
            _logger.LogInformation($"Удалили услугу с id {id}");

            return RedirectToAction("Index"); //на страницу админа
        }
    }
}
