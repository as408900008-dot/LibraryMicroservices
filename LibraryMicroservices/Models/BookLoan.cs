using System;

namespace LibraryMicroservices_docker.Models
{
    public class BookLoan
    {
        public string Id { get; set; }
        public string BookId { get; set; }
        public string UserId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public BookLoan()
        {
            Id = Guid.NewGuid().ToString();
            LoanDate = DateTime.Now;
        }
    }
}