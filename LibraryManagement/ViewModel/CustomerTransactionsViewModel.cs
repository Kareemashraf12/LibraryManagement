using LibraryManagement.Models;
using System.Collections.Generic;

namespace LibraryManagement.ViewModels
{
    public class CustomerTransactionsViewModel
    {
        public Customer Customer { get; set; }
        public List<CustomerTransaction> Transactions { get; set; }
    }
}
