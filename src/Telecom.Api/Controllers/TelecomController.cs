using Microsoft.AspNetCore.Mvc;
using Prometheus;

namespace Telecom.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelecomController : ControllerBase
    {
        private static readonly Counter RequestCounter =
            Metrics.CreateCounter("telecom_requests_total", "Total requests");

        private static readonly Histogram RequestDuration =
            Metrics.CreateHistogram("telecom_request_duration_seconds", "Request duration");

        [HttpGet("tv")]
        public IActionResult GetTv()
        {
            RequestCounter.Inc();

            using (RequestDuration.NewTimer())
            {
                return Ok("TV OK");
            }
        }
    }
}
