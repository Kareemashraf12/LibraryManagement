using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDebt { get; set; } = 0;

        // Not coming from the form
        [BindNever]
        public string ImagePath { get; set; } = "/images/default.png";

        public bool IsDeleted { get; set; } = false;
    }
}
