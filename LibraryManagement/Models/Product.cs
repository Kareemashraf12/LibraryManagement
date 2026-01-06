using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace LibraryManagement.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الفئة مطلوبة")]
        public string Category { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(0, int.MaxValue, ErrorMessage = "الكمية يجب أن تكون 0 أو أكثر")]
        public int Quantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "الحد الأدنى يجب أن يكون 0 أو أكثر")]
        public int LowStockThreshold { get; set; } = 5;

        public bool IsDeleted { get; set; } = false;

       
    }
}
