using WebApi_Libros.Data;
using WebApi_Libros.DTos;
using WebApi_Libros.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LibrosController : ControllerBase
{
    private readonly AppDbContext _db;

    public LibrosController(AppDbContext db) => _db = db;

    /// <summary>
    /// Obtiene el catálogo completo de libros registrados.
    /// </summary>
    /// <remarks>
    /// Este endpoint devuelve una lista con el título, autor e ID de cada libro.
    /// </remarks>
    /// <returns>Una lista de objetos tipo Libro.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Libro>>> GetAll()
        => Ok(await _db.Libros.ToListAsync());


    /// <summary>
    /// Busca un libro específico mediante su identificador único.
    /// </summary>
    /// <param name="id">El ID numérico del libro a consultar.</param>
    /// <response code="200">Retorna el libro solicitado.</response>
    /// <response code="404">Si el libro con ese ID no existe en la base de datos.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<Libro>> GetById(int id)
    {
        var p = await _db.Libros.FindAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

/// <summary>
/// Registra un nuevo libro en el sistema.
/// </summary>
/// <param name="libroDto">Objeto que contiene el título y el autor del libro.</param>
/// <returns>El libro recién creado, incluyendo su ID asignado.</returns>
/// <response code="201">Libro creado exitosamente.</response>
/// <response code="400">Si los datos enviados son inválidos (ej: falta el título).</response>    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<Libro>> Create(LibroDto dto)
    {
        var libro = new Libro
        {
            Titulo = dto.Titulo,
            Autor = dto.Autor,
            Disponible = true
        };

        _db.Libros.Add(libro);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = libro.Id }, libro);
    }

    /// <summary>
    /// Actualiza la información de un libro existente.
    /// </summary>
    /// <remarks>
    /// Reemplaza todos los campos del libro. 
    /// Es necesario que el ID de la URL coincida con el registro en la base de datos.
    /// </remarks>
    /// <param name="id">El identificador único del libro que se desea actualizar.</param>
    /// <param name="libroDto">Objeto con los nuevos datos (Título, Autor, etc.).</param>
    /// <response code="204">Actualización exitosa. No se devuelve contenido.</response>
    /// <response code="400">Si los datos del libro son inválidos.</response>
    /// <response code="404">Si no existe un libro con el ID proporcionado.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, LibroDto dto)
    {
        var p = await _db.Libros.FindAsync(id);
        if (p == null) return NotFound();

        p.Titulo = dto.Titulo;
        p.Autor = dto.Autor;
        p.Disponible = true;

        await _db.SaveChangesAsync();
        return NoContent();  // 204
    }


    /// <summary>
    /// Elimina permanentemente un libro del catálogo.
    /// </summary>
    /// <param name="id">ID del libro que se desea borrar.</param>
    /// <response code="204">Operación exitosa, el libro ha sido removido.</response>
    /// <response code="404">No se encontró un libro con el ID proporcionado.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var libro = await _db.Libros.FindAsync(id);

        if (libro == null)
            return NotFound();

        _db.Libros.Remove(libro);
        await _db.SaveChangesAsync();

        return NoContent(); // 204
    }
}