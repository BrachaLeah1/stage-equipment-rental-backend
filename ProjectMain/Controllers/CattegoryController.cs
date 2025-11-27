using Microsoft.AspNetCore.Mvc;
using BL.Models;
using BL.Api;
using Bl.Api;
using System;
using System.Collections.Generic;

namespace ProjectMain.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CattegoryController : ControllerBase
    {
        private readonly IBlCattegory cattegory;

        public CattegoryController(Ibl manager)
        {
            cattegory = manager.Cattegory;
        }

        [HttpGet("getAll")]
        public IActionResult Get()
        {
            try
            {
                List<BlCattegory> categories = cattegory.Get();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
