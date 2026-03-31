using System;
using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.Models
{
    public class Review
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Введіть ваше ім'я")]
        [Display(Name = "Ваше ім'я")]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Виберіть оцінку")]
        [Range(1, 5, ErrorMessage = "Оцінка від 1 до 5")]
        [Display(Name = "Оцінка")]
        public int Rating { get; set; }
        
        [Required(ErrorMessage = "Введіть ваш відгук")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Відгук має бути від 5 до 500 символів")]
        [Display(Name = "Ваш відгук")]
        public string Comment { get; set; } = string.Empty;
        
        [Display(Name = "Дата")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Display(Name = "Опубліковано")]
        public bool IsApproved { get; set; } = false;
        
        public int? BookingId { get; set; }
    }
}