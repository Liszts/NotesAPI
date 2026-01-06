using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.Data;
using NotesApi.Models;
using System.Security.Claims;

namespace NotesApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("notes")]
    public class NotesController(AppDbContext context) : ControllerBase
    {
        int GetCurrentUserId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return idClaim != null && int.TryParse(idClaim.Value, out int userId) ? userId : 0;
        }

        [HttpGet]
        public IActionResult GetNotes()
        {
            var userId = GetCurrentUserId();
            return Ok(context.Notes.Where(n => n.UserId == userId).ToList());
        }

        [HttpPost]
        public IActionResult CreateNote([FromBody] Note note)
        {
            note.Id = 0;
            note.UserId = GetCurrentUserId();

            context.Notes.Add(note);
            context.SaveChanges();

            return Created("", note);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateNote(int id, [FromBody] Note updatedNote)
        {
            var userId = GetCurrentUserId();
            var note = context.Notes.FirstOrDefault(n => n.Id == id);

            if (note == null)
                return NotFound();

            if (note.UserId != userId)
                return Unauthorized();

            note.Content = updatedNote.Content;
            context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteNote(int id)
        {
            var note = context.Notes.FirstOrDefault(n => n.Id == id);
            if (note == null)
                return NotFound();

            if (note.UserId != GetCurrentUserId())
                return Unauthorized();

            context.Notes.Remove(note);
            context.SaveChanges();

            return NoContent();
        }
    }
}