using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication15.DTOs;
using WebApplication15.Interfaces;
using WebApplication15.Model;

namespace WebApplication15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(IRepository<Student> repository, IMapper mapper) : ControllerBase
    {
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var stds = await repository.GetAllAsync();
            return Ok(stds);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] StudentDto model)
        {
            Student std = mapper.Map<Student>(model);
            await repository.AddAsync(std);
            return Ok(std);
        }
    }
}