using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace S2SBridge.API.Controllers
{
    public sealed class AuthorizationTestController
        : ApiBaseController
    {
        [Authorize(Policy = "StudentOnly")]
        [HttpGet("student")]
        public IActionResult Student()
        {
            return Ok("Student access granted");
        }

        [Authorize(Policy = "FounderOnly")]
        [HttpGet("founder")]
        public IActionResult Founder()
        {
            return Ok("Founder access granted");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpGet("admin")]
        public IActionResult Admin()
        {
            return Ok("Admin access granted");
        }
    }
}