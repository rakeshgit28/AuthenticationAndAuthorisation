using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAndAuthorisation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetSecureData()
        {
            return Ok("This is protected data");
        }
        [HttpGet("Student")]
        [Authorize(Roles = "Student,user")]
        public IActionResult GetStudentData()
        {
            return Ok("This is Student data");
        }

        [HttpGet("user")]
        [Authorize(Roles = "user")]
       
        public IActionResult GetUserData()
        {
            return Ok("This is User data");
        }
    }
}
