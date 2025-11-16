using System;
using InvoiceApp.Models;
using InvoiceApp.Models.ViewModel;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceApp.Controllers;

[Route("product")]
public class ProductController(DapperDbService db) : Controller
{
    private readonly DapperDbService _db = db;

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = new ProductViewModel
        {
            Product = new Product(),
            Products = await _db.GetAllProductsAsync()
        };
        return View(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(ProductViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _db.CreateProductAsync(model.Product);
            model.Products = await _db.GetAllProductsAsync();
            model.Product = new Product();
            ModelState.Clear();
        }
        return View(model);
    }
}