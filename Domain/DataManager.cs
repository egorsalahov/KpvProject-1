using MyCompany.Domain.Repositories.Abstract;

namespace MyCompany.Domain
{
    public class DataManager
    {
        public IServiceCaregoriesRepository ServiceCaregories { get; set; }

        public IServicesRepository Services { get; set; }

        public DataManager(IServiceCaregoriesRepository serviceCaregoriesRepository, IServicesRepository servicesRepository)
        {
            ServiceCaregories = serviceCaregoriesRepository;
            Services = servicesRepository;
        }
    }
}
