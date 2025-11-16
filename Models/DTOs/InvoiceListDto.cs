using System;

namespace InvoiceApp.Models.DTOs;

public class InvoiceListDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = null!;
    public DateTime InvoiceDate { get; set; }
    public decimal Total { get; set; }
}