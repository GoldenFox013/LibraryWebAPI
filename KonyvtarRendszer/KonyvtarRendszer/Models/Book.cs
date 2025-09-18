using System.ComponentModel.DataAnnotations;

namespace KonyvtarRendszer.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; }

        [StringLength(13)]
        public string ISBN { get; set; }

        public int PublishYear { get; set; }

        [StringLength(50)]
        public string Genre { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
