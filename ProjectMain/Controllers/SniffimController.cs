using Microsoft.AspNetCore.Mvc;
using BL.Models;
using BL.Api;
using Bl.Api;
using Dal.Models;
using System;
using System.Collections.Generic;

namespace ProjectMain.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SniffimController : ControllerBase
    {
        private readonly IBlSniffim sniffim;

        public SniffimController(Ibl manager)
        {
            sniffim = manager.Sniffim;
        }

        [HttpGet("getAll")]
        public IActionResult Get()
        {
            try
            {
                List<BlSniffim> sniffimList = sniffim.Get();
                return Ok(sniffimList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("Update")]
        public IActionResult Update(BlSniffim o)
        {
            try
            {
                sniffim.Update(o);
                return Ok(sniffim.Get());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Add")]
        public IActionResult Create(BlSniffim o)
        {
            try
            {
                sniffim.Create(o);
                return Ok(sniffim.Get());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
