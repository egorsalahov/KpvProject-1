using MyCompany.Domain.Entities;

namespace MyCompany.Domain.Repositories.Abstract
{
    public interface IServiceCaregoriesRepository
    {
        Task<IEnumerable<ServiceCategory>> GetServiceCategoriesAsync(); //read (из crud)
        Task<ServiceCategory?> GetServiceCategoryByIdAsync(int id); //read (из crud)
        Task SaveServiceCategoryAsync(ServiceCategory entity); //create + update 
        Task DeleteServiceCategoryAsync(int id); //delete
    }
}
