using eKyc.API.Interface;
using Microsoft.AspNetCore.Mvc;

namespace eKyc.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DlqController : ControllerBase
    {
        private readonly IDlqService _lqService;

        public DlqController(IDlqService lqService)
        {
            _lqService = lqService;
        }

        [HttpGet("smtp")]
        public async Task<IActionResult> GetDlqDataAsync()
        {
            var dlqData = await _lqService.GetDlqDataAsync();
            return Ok(dlqData);
        }
        [HttpGet("smtp/first")]
        public async Task<IActionResult> GetFirstDlqDataAsync()
        {
            var message = await _lqService.GetFirstDlqDataAsync();
            if (message == null)
            {
                return NotFound("No messages found in the DLQ.");
            }
            return Ok(message);
        }
    }
}
