using Microsoft.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace HelpDeskApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории")]
        [Display(Name = "Категория товара")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
