namespace MyCompany.Domain.Entities
{
    public class ServiceCategory : EntityBase
    {
        //объявляем тут связь 1-ко-многим для ef
        public ICollection<Service>? Services { get; set; } 
    }
}
