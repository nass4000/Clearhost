using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WordpressHostingService.Api.Models;
using WordpressHostingService.Api.Services;

namespace WordpressHostingService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HostingController : ControllerBase
    {
        private readonly IWordpressService _wordpressService;

        public HostingController(IWordpressService wordpressService)
        {
            _wordpressService = wordpressService;
        }

        [HttpGet("plans")]
        public ActionResult<IEnumerable<HostingPlan>> GetHostingPlans()
        {
            var plans = _wordpressService.GetHostingPlans();
            return Ok(plans);
        }

        [HttpPost("create-instance")]
        public ActionResult<WordpressInstance> CreateInstance([FromBody] WordpressInstance instance)
        {
            if (instance == null)
            {
                return BadRequest("Invalid instance data.");
            }

            var createdInstance = _wordpressService.CreateInstance(instance);
            return CreatedAtAction(nameof(GetInstance), new { id = createdInstance.InstanceId }, createdInstance);
        }

        [HttpGet("instances/{id}")]
        public ActionResult<WordpressInstance> GetInstance(string id)
        {
            var instance = _wordpressService.GetInstanceById(id);
            if (instance == null)
            {
                return NotFound();
            }
            return Ok(instance);
        }

        [HttpDelete("instances/{id}")]
        public IActionResult DeleteInstance(string id)
        {
            var result = _wordpressService.DeleteInstance(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}