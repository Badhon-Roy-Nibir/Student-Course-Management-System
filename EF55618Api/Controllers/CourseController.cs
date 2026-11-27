using AutoMapper;
using EF55618Api.Data;
using EF55618Api.Data.Entities;
using EF55618Api.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EF55618Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseController(FinalContext _context, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetList()
        {
            var courses = _context.Courses.Include(e => e.Batch).ToList();
            var dtos = _mapper.Map<List<CourseDTO>>(courses);
            return Ok(dtos);
        }
        [Authorize(Roles ="Admin")]
        [HttpPost("Save")]
        public IActionResult Save(CourseSaveDTO model)
        {
            if(ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var dto = _mapper.Map<Course>(model);

            if(!_context.Courses.Any(e=>e.CourseCode == dto.CourseCode))
            {
                _context.Courses.Add(dto);
            }
            else
            {
                _context.Courses.Update(dto);
            }
            _context.SaveChanges();
            return Ok("Course Saved!");

        }
        [Authorize(Roles ="Admin")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var cs = _context.Courses.Find(id);
            if (cs == null)
            {
                return NotFound("Not Found!");
            }
            _context.Courses.Remove(cs);
            _context.SaveChanges();
            return Ok("Course Deleted!");

        }
        
    }
}
