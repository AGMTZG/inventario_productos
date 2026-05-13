public enum MovimientoTipo
{
    IN, 
    OUT,
    TRANSFER
}

public class Movimiento
{
    public int? Id { get; set; }
    public int ProductId { get; set; }
    public int? SourceStoreId { get; set; }
    public int? TargetStoreId { get; set; }     
    public int Quantity { get; set; }
    public DateTime Timestamp { get; set; }
    public MovimientoTipo Type { get; set; }
}
