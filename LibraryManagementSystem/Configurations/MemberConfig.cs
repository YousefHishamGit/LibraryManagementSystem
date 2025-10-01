using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Configurations
{
    internal class MemberConfig : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.Name).HasColumnType("Varchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("Varchar").HasMaxLength(50);
            builder.HasCheckConstraint("CK_Member_Email", "Email LIKE '_%@_%.__%'");
            builder.Property(x=>x.PhoneNumber).HasColumnType("Varchar").HasMaxLength(11);
            builder.HasCheckConstraint("CK_Member_PhoneNumber", "LEN(PhoneNumber)=11 AND PhoneNumber  LIKE '01%'");
            builder.Property(x => x.Address).HasColumnType("Varchar").HasMaxLength(100);
            builder.Property(x => x.MembershipDate).HasDefaultValueSql("GETDATE()");
            builder.Property(x=>x.Status).HasConversion<string>();

        }
    }
}
