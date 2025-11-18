using Require.Models.Entities;
using System.ComponentModel.DataAnnotations;

public class Request
{
    [Key]
    public int RequestId { get; set; }
    public DateTime RequestDate { get; set; }
    public int QttItens { get; set; }

    // Relação com o usuário
    public int RequestUserId { get; set; }
    public RequestUser? GetRequestUser { get; set; }

    // Relação com o tipo
    public int RequestTypeId { get; set; }
    public RequestType? RequestType { get; set; }

    // Relação com os itens
    public ICollection<RequestItens>? RequestItens { get; set; }

    // Relação 1:1 com RequestDetails
    public RequestDetails? RequestDetails { get; set; }
}
