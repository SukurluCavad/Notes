using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.DAL;
using NotesApi.Models;
using System.CodeDom;

namespace NotesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotestController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public NotestController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            var notes= await _dbContext.Notes.ToListAsync();
            return Ok(notes);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetNote(int id)
        {
            var note=await _dbContext.Notes.FindAsync(id);
            
            if(note is null)
            {
                return NotFound("Belə bir note mövcud deyil");
            }

            return Ok(note);    
        }

        [HttpPost]

        public async Task<IActionResult> CreateNote(Note note)
        {
            _dbContext.Notes.Add(note);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetNotes), new { id = note.Id }, note);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateNote(int id,Note note)
        {
            var result = await _dbContext.Notes.FindAsync(id);
            if (result is null)
                return NotFound();

            result.Title=note.Title;
            result.Content=note.Content;

            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_dbContext.Notes.Any(x => x.Id == id))
                    return NotFound();
                else
                    throw;

            }

            return NoContent(); 
   
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteNote(int id)
        {
            var note = await _dbContext.Notes.FindAsync(id);
            if(note is null)
            {
                return NotFound();  
            }

             _dbContext.Notes.Remove(note); 
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }


    }
}
