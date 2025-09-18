
namespace KonyvtarRendszer.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; }
        public int PublishYear { get; set; }
        public string Genre { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; internal set; }
    }
}
