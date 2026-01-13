using Microsoft.AspNetCore.Mvc;
using MyCompany.Domain.Entities;

namespace MyCompany.Controllers.Admin
{
    public partial class AdminController
    {
        public async Task<IActionResult> ServiceCategoriesEdit(int id)
        {
            //неизвсестный id - создаем новую категорию
            //известный id - изменяем существующую категорию
            ServiceCategory? entity = id == default ? new ServiceCategory() : await _dataManager.ServiceCaregories.GetServiceCategoryByIdAsync(id);

            return View(entity);
        }

        [HttpPost]
        public async Task<IActionResult> ServiceCategoriesEdit(ServiceCategory entity)
        {
            //если в модели есть ошибки возвращаем на доработку
            if (!ModelState.IsValid)
            {
                return View(entity); 
            }

            await _dataManager.ServiceCaregories.SaveServiceCategoryAsync(entity);
            _logger.LogInformation($"Сохранили категорию с id {entity.Id}");

            return RedirectToAction("Index"); //в панель админа
        }

        [HttpPost]
        public async Task<IActionResult> ServiceCategoriesDelete(int id)
        {
            //нет каскадного удаления (в целях защиты от дурака)
            //перед удалением категории нужно удалить все услуги
            //у которых есть ссылки на эту категорию
            await _dataManager.ServiceCaregories.DeleteServiceCategoryAsync(id);
            _logger.LogInformation($"Удалили категорию с id {id}");

            return RedirectToAction("Index"); //в панель админа
        }
    }
}
