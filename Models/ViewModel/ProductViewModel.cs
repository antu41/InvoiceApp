namespace InvoiceApp.Models.ViewModel
{
    
    public class ProductViewModel
    {
        public Product Product { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}
