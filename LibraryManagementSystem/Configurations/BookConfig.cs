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
    internal class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(x => x.Title).HasColumnType("Varchar").HasMaxLength(50);
            builder.Property(x => x.Price).HasPrecision(6, 2);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Book_PublicationYear", "[PublicationYear] Between 1950 AND YEAR(GETDATE())");
                t.HasCheckConstraint("Ck_Book_AvailableCopies", "[AvailableCopies] <= [TotalCopies]");
            });
        }
    }
}
