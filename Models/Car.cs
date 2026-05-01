using System.ComponentModel.DataAnnotations;

namespace CarParkWebApp.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Модель є обов'язковою")]
        [StringLength(100, ErrorMessage = "Модель не може перевищувати 100 символів")]
        [Display(Name = "Модель")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Рік випуску є обов'язковим")]
        [Range(1886, 2100, ErrorMessage = "Некоректний рік випуску")]
        [Display(Name = "Рік випуску")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Ціна є обов'язковою")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ціна має бути більше 0")]
        [Display(Name = "Ціна ($)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Виробник є обов'язковим")]
        [Display(Name = "Виробник")]
        public int ManufacturerId { get; set; }

        public Manufacturer? Manufacturer { get; set; }
    }
}
