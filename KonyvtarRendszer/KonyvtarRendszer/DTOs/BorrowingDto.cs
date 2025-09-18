namespace KonyvtarRendszer.DTOs
{
    public class BorrowingDto
    {
        public int Id { get; set; }

        public string BookTitle { get; set; }

        public string MemberName { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public DateTime DueDate { get; set; }
    }
}
