using MyCompany.Domain.Entities;

namespace MyCompany.Domain.Repositories.Abstract
{
    public interface IServicesRepository
    {
        Task<IEnumerable<Service>> GetServicesAsync(); //read (из crud)
        Task<Service?> GetServiceByIdAsync(int id); //read (из crud)
        Task SaveServiceAsync(Service entity); //create + update 
        Task DeleteServiceAsync(int id); //delete
    }
}
