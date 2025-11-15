using Microsoft.AspNetCore.Mvc;
using fireApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Hangfire;
using fireApp.Services;

namespace fireApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly ILogger<DriversController> _logger;
        private static List<Driver> drivers = new List<Driver>();

        public DriversController(ILogger<DriversController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public IActionResult AddDrivers(Driver driver)
        {
            if (ModelState.IsValid) {
                drivers.Add(driver);

                var jobId=BackgroundJob.Enqueue<IServiceManagement>(x=> x.SendEmail());

                return CreatedAtAction("GetDriver", new { id = driver.Id }, driver);
            }
            return BadRequest(ModelState);
        }

        [HttpGet("{id}")]
        public IActionResult GetDriver(Guid id)
        {
            var d = drivers.FirstOrDefault(x => x.Id == id);
            if (d == null) return NotFound();
            return Ok(d);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDriver(Guid id)
        {
            var d = drivers.FirstOrDefault(x => x.Id == id);
            if (d == null) return NotFound();
            //drivers.Remove(d);
            d.Status = 0; // inactive
            return NoContent();     
        }

    }
}