using System.ComponentModel.DataAnnotations;

namespace Require.Models.Entities
{
    public class RequestType
    {
        [Key]
        public int RequestTypeId { get; set; }
        public string Type {  get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int RequestId { get; set; }
        public ICollection<Request>? Request { get; set; }
    }
}
