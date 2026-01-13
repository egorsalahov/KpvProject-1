using MyCompany.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyCompany.Domain.Entities
{
    public class Service : EntityBase
    {
        [Display(Name = "Выборите категорию, к которой относится услуга")]
        public int? ServiceCategoryId { get; set; } //id сервиса

        public ServiceCategory? ServiceCategory{ get; set; }

        [Display(Name = "Краткое описание")]
        [MaxLength(3_000)]
        public string? DescriptionShort { get; set; }

        [Display(Name = "Описание")]
        [MaxLength(100_000)]
        public string? Description { get; set; }

        [Display(Name = "Картинка")]
        public string? Photo {  get; set; }

        [Display(Name = "Тип услуги")]
        public ServiceTypeEnum Type { get; set; }
    }
}
