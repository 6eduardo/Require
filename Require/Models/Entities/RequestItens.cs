using System.ComponentModel.DataAnnotations;

namespace Require.Models.Entities
{
    public class RequestItens
    {
        [Key]
        public int RequestItensId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public int RequestId { get; set; }
        public Request? Request { get; set; }

    }
}
