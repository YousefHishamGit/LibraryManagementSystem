using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
     enum Status
    {
       
        Active=1,
        Suspended,
    }
    internal class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;

        public DateTime MembershipDate { get; set; }
        public Status Status { get; set; }
        public ICollection<MemberLoans> MemberLoans { get; set; } = null!;

    }
}
