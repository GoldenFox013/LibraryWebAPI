using System.Reflection.Metadata;

namespace KonyvtarRendszer.DTOs
{
    public class CreateMemberDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email {  get; set; } = string.Empty;
        public string PhoneNumber { get; set; }
    }
}
