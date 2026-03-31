using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.Models
{
    public class Table
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Назва столу обов'язкова")]
        [Display(Name = "Назва столу")]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Кількість місць")]
        [Range(1, 20, ErrorMessage = "Від 1 до 20 місць")]
        public int Capacity { get; set; }
        
        [Display(Name = "Розташування")]
        public string Location { get; set; } = "main";
        
        [Display(Name = "Активний")]
        public bool IsActive { get; set; } = true;
        
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;
        
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}