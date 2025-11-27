using Bl.Api;
using BL.Api;
using BL.Models;
using Dal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IBlProducts products;

        public ProductsController(Ibl manager)
        {
            products = manager.Products;
        }

        [HttpGet("getAll")]
        public IActionResult Get()
        {
            try
            {
                List<BlProduct> productList = products.Get();
                return Ok(productList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("getByCattegory/{cat}")]
        public IActionResult GetByCattegory(int cat)
        {
            try
            {
                List<BlProduct> productList = products.GetByCattegory(cat);
                return Ok(productList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("getById/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                BlProduct product = products.GetById(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("Update")]
        public IActionResult Update(BlProduct o)
        {
            try
            {
                products.Update(o);
                return Ok(products.Get());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Add")]
        public IActionResult Create(BlProduct o)
        {
            try
            {
                products.Create(o);
                return Ok(products.Get());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
