using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
     enum LoanStatus
    {
        
        Borrowed=1,
        Returned,
        Overdue
    }
    internal class Loan
    {
        public int Id { get; set; }
        public DateTime LoanDate { get; set; }
        public LoanStatus Status { get; set; }
        public Fine Fine { get; set; } = null!;
    }
}
