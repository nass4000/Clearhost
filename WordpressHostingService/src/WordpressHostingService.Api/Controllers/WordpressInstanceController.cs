using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WordpressHostingService.Api.Models;
using WordpressHostingService.Api.Services;

namespace WordpressHostingService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WordpressInstanceController : ControllerBase
    {
        private readonly IWordpressService _wordpressService;

        public WordpressInstanceController(IWordpressService wordpressService)
        {
            _wordpressService = wordpressService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WordpressInstance>>> GetAllInstances()
        {
            var instances = await _wordpressService.GetAllInstancesAsync();
            return Ok(instances);
        }

        [HttpPost]
        public async Task<ActionResult<WordpressInstance>> CreateInstance([FromBody] WordpressInstance instance)
        {
            if (instance == null)
            {
                return BadRequest("Instance cannot be null.");
            }

            var createdInstance = await _wordpressService.CreateInstanceAsync(instance);
            return CreatedAtAction(nameof(GetAllInstances), new { id = createdInstance.InstanceId }, createdInstance);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInstance(string id)
        {
            var result = await _wordpressService.DeleteInstanceAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WordpressInstance>> GetInstanceById(string id)
        {
            var instance = await _wordpressService.GetInstanceByIdAsync(id);
            if (instance == null)
            {
                return NotFound();
            }
            return Ok(instance);
        }
    }
}