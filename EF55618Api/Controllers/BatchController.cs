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
    public class BatchController(FinalContext _context, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetList()
        {
            var batches = _context.Batches.ToList();
            var dtos = _mapper.Map<List<BatchDTO>>(batches);
            return Ok(dtos);
        }
        [Authorize]
        [HttpPost("Save")]
        public IActionResult Save(BatchDTO model)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var dto = _mapper.Map<Batch>(model);

            if (!_context.Batches.Any(e => e.BatchId == dto.BatchId))
            {
                _context.Batches.Add(dto);
            }
            else
            {
                _context.Batches.Update(dto);
            }
            _context.SaveChanges();
            return Ok("Batch Saved!");

        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var batch = _context.Batches.Find(id);
            if (batch == null)
            {
                return NotFound("Not Found!");
            }
            _context.Batches.Remove(batch);
            _context.SaveChanges();
            return Ok("Batch Deleted!");

        }
    }
}
