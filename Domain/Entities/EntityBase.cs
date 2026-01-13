using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MyCompany.Domain.Entities
{
    public abstract class EntityBase
    {
        public int Id { get; set; } //в ef будет автоматически как pk

        [Required(ErrorMessage = "Заполните название")] //обязательно для заполнения в бд
        [Display(Name = "Название")]
        [MaxLength(200)]
        public string? Title { get; set; }

        public DateTime DateCreated { get; set; }

        protected EntityBase()
        {
            DateCreated = DateTime.UtcNow;
        }
       
    }
}
