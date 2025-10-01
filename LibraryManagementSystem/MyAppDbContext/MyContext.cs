using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.MyAppDbContext
{
    internal class MyContext:DbContext
    {
        public DbSet<Models.Author> Authors { get; set; } = null!;
        public DbSet<Models.Book> Books { get; set; } = null!;
        public DbSet<Models.Category> Categories { get; set; } = null!;
        public DbSet<Models.Loan> Loans { get; set; } = null!;
        public DbSet<Models.Member> Members { get; set; } = null!;
        public DbSet<Models.MemberLoans> MemberLoans { get; set; } = null!;
        public DbSet<Models.Fine> Fine { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .;Database = LibraryManagementSys; Trusted_Connection = true ; TrustServerCertificate = true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Assigned
            modelBuilder.Entity<Models.Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                ;
            //classified
            modelBuilder.Entity<Models.Category>()
                .HasMany(c => c.Books)
                .WithOne(b => b.Category)
                ;
            //memberloans
            modelBuilder.Entity<Models.MemberLoans>()
                .HasKey(ml => new { ml.BookId, ml.MemberId, ml.LoanId });

        }
    }
}
