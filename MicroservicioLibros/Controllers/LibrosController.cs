// 📂 Pega este archivo en: MicroservicioLibros/Controllers/LibrosController.cs
using Microsoft.AspNetCore.Mvc;
using MicroservicioLibros.Data;
using MicroservicioLibros.Models;

namespace MicroservicioLibros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly LibroContext _context;

        public LibrosController(LibroContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Libro>> GetLibros()
        {
            return _context.Libros.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Libro> GetLibro(int id)
        {
            var libro = _context.Libros.Find(id);
            if (libro == null) return NotFound();
            return libro;
        }

        [HttpPost]
        public ActionResult<Libro> PostLibro(Libro libro)
        {
            _context.Libros.Add(libro);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetLibro), new { id = libro.Id }, libro);
        }

        [HttpPut("{id}")]
        public IActionResult PutLibro(int id, Libro libro)
        {
            if (id != libro.Id) return BadRequest();
            _context.Entry(libro).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteLibro(int id)
        {
            var libro = _context.Libros.Find(id);
            if (libro == null) return NotFound();

            _context.Libros.Remove(libro);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
