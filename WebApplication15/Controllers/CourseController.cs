using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication15.Interfaces;
using WebApplication15.Model;

namespace WebApplication15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(IRepository<Course> repository) : ControllerBase
    {
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var crs = await repository.GetAllAsync();
            return Ok(crs);
        }
    }
}