using System.ComponentModel.DataAnnotations;

namespace HelpDeskApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите артикул")]
        [Display(Name = "Артикул (SKU)")]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите наименование товара")]
        [Display(Name = "Наименование товара")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Цена (₽)")]
        [Range(0.01, 10000000, ErrorMessage = "Укажите корректную цену")]
        public decimal Price { get; set; }

        [Display(Name = "Остаток на складе (шт.)")]
        [Range(0, 1000000, ErrorMessage = "Количество не может быть отрицательным")]
        public int Quantity { get; set; }

        [Display(Name = "Мин. остаток")]
        public int MinQuantity { get; set; } = 5;

        [Display(Name = "Последнее обновление")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Кладовщик")]
        public string? UpdatedBy { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
