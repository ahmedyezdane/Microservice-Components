namespace Components.MessageBus.Messages.Product;

public class ProductDetailMessage : IMessage
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price {get; set; }
    public int AvailableStock {get; set; }
    public string Slug {get; set; }
    public int BrandId {get; set; }
    public string BrandTitle {get; set; }
    public int CategoryId {get; set; }
    public string CategoryTitle {get; set; }
}
