using System;
using InvoiceApp.Models;
using InvoiceApp.Models.ViewModel;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceApp.Controllers;

[Route("customer")]
public class CustomerController(DapperDbService db) : Controller
{
    private readonly DapperDbService _db = db;

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = new CustomerViewModel
        {
            Customer = new Customer(),
            Customers = await _db.GetAllCustomersAsync()
        };
        return View(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CustomerViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _db.CreateCustomerAsync(model.Customer);
            model.Customers = await _db.GetAllCustomersAsync();
            model.Customer = new Customer(); 
            ModelState.Clear();
        }
        return View(model);
    }
}