using LibraryManagementSystem.Models;
using LibraryManagementSystem.MyAppDbContext;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    internal class Program
    {
        public static bool BorrowedBook(int memberId, int bookId,int borrowDay,MyContext dbcontext)
        {
            var member = dbcontext.Members.FirstOrDefault(m=>m.Id==memberId);

            if(member is null || member.Status==Status.Suspended)return false;
            var book = dbcontext.Books.FirstOrDefault(b => b.Id == bookId);
            if (book is null || book.AvailableCopies <= 0) return false;
            var loan = new Loan();
            dbcontext.Loans.Add(loan);

            MemberLoans memberLoan = new MemberLoans
            {
                Loan = loan,
                MemberId = memberId,
                BookId = bookId,
                DueDate = DateTime.Now.AddDays(borrowDay),
            };
            dbcontext.MemberLoans.Add(memberLoan);
            book.AvailableCopies -= 1;
            dbcontext.SaveChanges();
            return true;



        }
        public static bool returnedBook(int memberId,int bookId,MyContext dbcontext)
        {
            var member = dbcontext.Members.FirstOrDefault(m => m.Id == memberId);
            var book = dbcontext.Books.FirstOrDefault(b => b.Id == bookId);
            var memberLoan =dbcontext.MemberLoans.Include(ml=>ml.Loan)
                .FirstOrDefault(m=>m.BookId== bookId && m.MemberId==memberId && m.ReturnDate==null );
            var loan = memberLoan?.Loan;
            if (member is null || book is null || memberLoan is null) return false;
            memberLoan.ReturnDate = memberLoan.DueDate.AddDays(5);
            book.AvailableCopies += 1;
            if(memberLoan.ReturnDate.Value.Date > memberLoan.DueDate.Date)
            {
                var daysLate = (memberLoan.ReturnDate.Value.Date - memberLoan.DueDate.Date).Days;
                decimal? fineAmount =0.25M * book?.Price * daysLate;
                var fine = new Fine
                {
                    Loan =loan,
                    Amount = fineAmount ?? 0,
                };
                dbcontext.Fine.Add(fine);
                member.Status = Status.Suspended;
                loan.Status = LoanStatus.Overdue;
               

            }
            else
            {
                loan.Status = LoanStatus.Returned;
                
                
            }
            dbcontext.SaveChanges();

            return true;
        }
        static void Main(string[] args)
        {
            var context = new MyContext();

            if (MyAppDbContext.MyContextSeed.SeedData(context))
            {
                Console.WriteLine("Data seeding successfully");
            }
            #region Q1
            //var Books = context.Books.Where(b => b.Price > 300)
            //                    .Select(b => new
            //                    {
            //                        b.Title,
            //                        CatTitile = b.Category.Title,
            //                        AuthorName = b.Author.FirstName + b.Author.LastName,
            //                    });
            //foreach (var book in Books)
            //{
            //    Console.WriteLine($"Title: {book.Title}, Category: {book.CatTitile}, Author: {book.AuthorName}");
            //}
            #endregion
            #region Q2
            //var auth = context.Authors.Join(context.Books, a => a.Id, b => b.AuthorId, (a, b) => new 
            //{ a, b }
            //);
            //foreach (var a in auth)
            //{
            //    Console.WriteLine($"Author: {a.a.FirstName} {a.a.LastName},  **Book: {a.b.Title}");


            //}



            #endregion
            #region Q3
            //int memberId = 1;
            //int bookId = 2;
            //int borrowDay = 5;
            //bool isBorrowed = BorrowedBook(memberId, bookId, borrowDay, context);
            //if (isBorrowed)
            //{
            //    Console.WriteLine("Book borrowed successfully.");
            //}
            //else
            //{
            //    Console.WriteLine("Failed to borrow the book.");
            //}

            #endregion
            #region Q4
            //int memberId = 1;
            //int bookId = 2;
            //bool isReturned = returnedBook(memberId, bookId, context);
            //if (isReturned)
            //{
            //    Console.WriteLine("Book returned successfully.");
            //}
            //else
            //{
            //    Console.WriteLine("Failed to return the book.");
            //}
            #endregion
            #region Q5
            //var MemberIds = context.MemberLoans.
            //                            Join(context.Loans, m => m.LoanId, l => l.Id, (m, l) => new { m, l })
            //                            .Where(x=>x.m.Member.Status==Status.Active)
            //    ;
            //foreach (var memberId in MemberIds)
            //{
            //    Console.WriteLine($"MemberId: {memberId.m.MemberId},  MemberName: {memberId.m.Member.Name}");
            //}


            #endregion


        }
    }
}
