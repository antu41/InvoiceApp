using System;

namespace InvoiceApp.Models.ViewModel;

using Microsoft.AspNetCore.Mvc.Rendering;

public class SellViewModel
{
    public int CustomerId { get; set; }
    public List<SelectListItem> Customers { get; set; } = new();
    public List<SellItem> Items { get; set; } = new();
}

public class SellItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}