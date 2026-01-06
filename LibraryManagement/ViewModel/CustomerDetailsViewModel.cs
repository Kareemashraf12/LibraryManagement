using LibraryManagement.Models;
using System;
using System.Collections.Generic;

namespace LibraryManagement.ViewModels
{
    public class CustomerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        public decimal TotalDebt { get; set; }

        public string? ImagePath { get; set; }

        public List<CustomerTransaction> Transactions { get; set; }
            = new List<CustomerTransaction>();
    }
}
