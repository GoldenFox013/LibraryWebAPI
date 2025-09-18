namespace KonyvtarRendszer.DTOs
{
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;
        public string Author {  get; set; } = string.Empty;
        public string ISBN { get; set; }
        public int PublishYear { get; set; }
        public string Genre { get; set; }
    }
}
