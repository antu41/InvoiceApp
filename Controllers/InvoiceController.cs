using System;
using System.Data;
using InvoiceApp.Models;
using InvoiceApp.Models.ViewModel;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Reporting.NETCore;

namespace InvoiceApp.Controllers;

[Route("invoice")]
public class InvoiceController : Controller
{
    private readonly DapperDbService _db;
    private readonly IWebHostEnvironment _env;

    public InvoiceController(DapperDbService db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
    }

    [HttpGet("sell")]
    public async Task<IActionResult> Sell()
    {
        var model = new SellViewModel();
        model.Customers = (await _db.GetAllCustomersAsync())
            .Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();

        ViewBag.Products = (await _db.GetAllProductsAsync())
            .Select(p => new SelectListItem($"{p.Name} - ৳{p.Price}", p.Id.ToString())).ToList();

        return View(model);
    }

    [HttpPost("sell")]
    public async Task<IActionResult> Sell(SellViewModel model)
    {
        if (!model.Items.Any(i => i.Quantity > 0))
            ModelState.AddModelError("", "Add at least one item.");

        if (ModelState.IsValid)
        {
            var products = await _db.GetAllProductsAsync();
            var invoice = new Invoice
            {
                CustomerId = model.CustomerId,
                Total = model.Items.Sum(i => products.First(p => p.Id == i.ProductId).Price * i.Quantity),
                Items = model.Items.Select(i => new InvoiceItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = products.First(p => p.Id == i.ProductId).Price
                }).ToList()
            };

            int id = await _db.CreateInvoiceAsync(invoice);
            return RedirectToAction("Generate", new { id });
        }

        model.Customers = (await _db.GetAllCustomersAsync())
            .Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
        ViewBag.Products = (await _db.GetAllProductsAsync())
            .Select(p => new SelectListItem($"{p.Name} - ৳{p.Price}", p.Id.ToString())).ToList();
        return View(model);
    }

    [HttpGet("list")]
    public async Task<IActionResult> List(int? customerId)
    {
        ViewBag.Customers = (await _db.GetAllCustomersAsync())
            .Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
        ViewBag.Selected = customerId;

        var invoices = await _db.GetInvoicesAsync(customerId);
        return View(invoices);
    }

    [HttpGet("generate/{id}")]
    public async Task<IActionResult> Generate(int id)
    {

        try
        {
            var data = await _db.GetInvoiceDetailsAsync(id);
            if (!data.Any()) return NotFound();

            var dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
            {
        new("CustomerName"),
        new("Email"),
        new("Phone"),
        new("Address"),
        new("InvoiceDate", typeof(DateTime)),
        new("Total", typeof(decimal)),
        new("ProductName"),
        new("Quantity", typeof(int)),
        new("Price", typeof(decimal)),
        new("ItemTotal", typeof(decimal))
            });

            foreach (var d in data)
            {
                dt.Rows.Add(
                    d.CustomerName, d.Email, d.Phone, d.Address,
                    d.InvoiceDate, d.Total,
                    d.ProductName, d.Quantity, d.Price,
                    d.Quantity * d.Price
                );
            }


            string path = Path.Combine(_env.ContentRootPath, "Reports", "InvoiceReport.rdlc");


            LocalReport report = new LocalReport();
            report.ReportPath = path;

            report.DataSources.Add(new ReportDataSource("DataSet1", dt));

            var pdfBytes = report.Render("PDF");

            return File(pdfBytes, "application/pdf", $"Invoice_{id}.pdf");
        }
        catch (System.Exception)
        {

            throw;
        }

    }
}