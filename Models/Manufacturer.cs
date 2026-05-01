using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CarParkWebApp.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва виробника є обов'язковою")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        [Display(Name = "Виробник")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Країна є обов'язковою")]
        [StringLength(100, ErrorMessage = "Країна не може перевищувати 100 символів")]
        [Display(Name = "Країна")]
        public string Country { get; set; } = string.Empty;

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
