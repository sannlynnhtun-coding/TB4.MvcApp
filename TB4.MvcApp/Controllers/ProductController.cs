using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TB4.MinimalApi.Database.AppDbContextModels;

namespace TB4.MvcApp.Controllers;

public class ProductController : Controller
{
    private readonly AppDbContext _db;

    public ProductController()
    {
        _db = new AppDbContext();
    }

    [ActionName("Index")] // Collin => Sann Lynn Htun
    public IActionResult ProductList()
    {
        try
        {
            var lst = _db.TblProducts.ToList();

            List<ProductModel> products = new List<ProductModel>();
            foreach (var item in lst)
            {
                products.Add(new ProductModel
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    IsDelete = item.IsDelete,
                    CreatedDateTime = item.CreatedDateTime,
                    ModifiedDateTime = item.ModifiedDateTime
                });
            }
            ProductListResponseModel model = new ProductListResponseModel
            {
                IsSuccess = true,
                Message = "Product list fetched successfully.",
                Data = products
            };

            return View("ProductList", model);
        }
        catch (Exception ex)
        {
            ProductListResponseModel model = new ProductListResponseModel
            {
                IsSuccess = false,
                Message = ex.ToString(),
                Data = new List<ProductModel>()
            };

            return View("ProductList", model);
        }
    }
}

public class ProductModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public bool IsDelete { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }
}

public class ProductListResponseModel
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public List<ProductModel> Data { get; set; } = new List<ProductModel>();
}