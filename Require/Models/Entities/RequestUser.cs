using System.ComponentModel.DataAnnotations;

namespace Require.Models.Entities
{
    public class RequestUser
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public ICollection<Request>? GetRequest { get; set; }
    }
}
