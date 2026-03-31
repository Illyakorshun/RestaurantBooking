using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Назва страви обов'язкова")]
        [Display(Name = "Назва страви")]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Категорія")]
        public string Category { get; set; } = "main";
        
        [Required(ErrorMessage = "Ціна обов'язкова")]
        [Range(1, 9999, ErrorMessage = "Ціна від 1 до 9999")]
        [Display(Name = "Ціна")]
        public decimal Price { get; set; }
        
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;
        
        [Display(Name = "Фото")]
        public string ImageUrl { get; set; } = string.Empty;
        
        [Display(Name = "Доступно")]
        public bool IsAvailable { get; set; } = true;
        
        [Display(Name = "Популярне")]
        public bool IsPopular { get; set; } = false;
        
        [Display(Name = "Калорії")]
        public int? Calories { get; set; }
        
        [Display(Name = "Час приготування (хв)")]
        public int? PreparationTime { get; set; }
    }
}