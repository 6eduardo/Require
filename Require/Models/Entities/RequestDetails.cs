using System.ComponentModel.DataAnnotations;

public class RequestDetails
{
    [Key]
    public int RequestDetailsId { get; set; }
    public string Description { get; set; } = string.Empty;

    // Relação 1:1 com Request (dependente)
    public int RequestId { get; set; }  // FK
    public Request? Request { get; set; }
}
