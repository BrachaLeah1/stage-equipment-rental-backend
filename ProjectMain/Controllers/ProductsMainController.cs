using Bl;
using Bl.Api;
using BL.Api;
using BL.Models;
using Dal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsMainController : ControllerBase
    {
        private readonly IBlProductsMain productsMain;
        private readonly IBlProducts products;

        public ProductsMainController(Ibl manager)
        {
            productsMain = manager.ProductsMain;
            products = manager.Products;
        }

        [HttpGet("GetByIdProduct")]
        public IActionResult GetByIdProduct(int id)
        {
            try
            {
                List<BlProductsMain> productsList = productsMain.GetByIdProduct(id);
                return Ok(productsList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("Update")]
        public IActionResult Update(int o)
        {
            try
            {
                productsMain.Update(o);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("notUse/{id}")]
        public IActionResult NotUse(int id)
        {
            try
            {
                productsMain.notUse(id);
                return Ok(products.Get());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Add")]
        public async Task<IActionResult> CreateAsync(BlProductsMain o)
        {
            try
            {
                await productsMain.CreateAsync(o);
                return Ok(products.Get());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Commented out methods left as they were in the original code
        //[HttpPost("Add")]
        //public IActionResult Create(BlProductsMain o)
        //{
        //    productsMain.Create(o);
        //    return Ok(products.Get());
        //}

        /*   [HttpDelete("Delete/{id}")]
           public IActionResult Delete(int id)
           {
               productsMain.Delete(id);
               return Ok(productsMain.Get());
           }*/
    }
}
