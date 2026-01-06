using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models
{
    public class CustomerTransaction
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string TransactionType { get; set; } // "Increase" or "Decrease"

        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string? Note { get; set; }
    }
}
