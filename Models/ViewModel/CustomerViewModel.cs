namespace InvoiceApp.Models.ViewModel
{
    
    public class CustomerViewModel
    {
        public Customer Customer { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
    }
}
