using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
     enum FineStatus
    {
        
        Pending=1,
        Paid
    }
    internal class Fine
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime PaidDate { get; set; }
        public FineStatus Status { get; set; }

        public int LoanId { get; set; }
        public Loan? Loan { get; set; } = null!;
    }
}
