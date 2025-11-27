using Microsoft.AspNetCore.Mvc;
using BL.Models;
using BL.Api;
using Bl.Api;
using Dal.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectMain.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IBlOrders order;

        public OrdersController(Ibl manager)
        {
            order = manager.Orders;
        }

        [HttpGet("getByIdCostumer/{id}")]
        public IActionResult Get(string id)
        {
            try
            {
                List<BlOrder> orders = order.GetByIdCustomer(id);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                // Log the exception here if you have a logging mechanism
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Add")]
        public IActionResult Create(List<BlOrder> o)
        {
            try
            {
                order.Create(o);
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception here if you have a logging mechanism
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
