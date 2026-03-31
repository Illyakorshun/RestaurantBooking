using System;
using System.ComponentModel.DataAnnotations;

namespace RestaurantBooking.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Оберіть стіл")]
        public int TableId { get; set; }
        
        [Display(Name = "Стіл")]
        public Table? Table { get; set; }
        
        [Required(ErrorMessage = "Введіть ваше ім'я")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я має бути від 2 до 100 символів")]
        [Display(Name = "Ім'я")]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Введіть номер телефону")]
        [Phone(ErrorMessage = "Невірний формат телефону")]
        [Display(Name = "Телефон")]
        public string CustomerPhone { get; set; } = string.Empty;
        
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        [Display(Name = "Email")]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Оберіть дату")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата")]
        public DateTime Date { get; set; }
        
        [Required(ErrorMessage = "Оберіть час")]
        [Display(Name = "Час")]
        public string Time { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Введіть кількість гостей")]
        [Range(1, 20, ErrorMessage = "Кількість гостей має бути від 1 до 20")]
        [Display(Name = "Кількість гостей")]
        public int Guests { get; set; }
        
        [Display(Name = "Додаткові побажання")]
        [StringLength(500, ErrorMessage = "Максимум 500 символів")]
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public string Status { get; set; } = "confirmed";
        
        public string? UserId { get; set; }
    }
}