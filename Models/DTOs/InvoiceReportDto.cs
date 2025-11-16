using System;

namespace InvoiceApp.Models.DTOs;

public class InvoiceReportDto
{
    public string CustomerName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal Total { get; set; }
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}