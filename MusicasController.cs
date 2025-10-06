using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportify_2.Context;
using Sportify_2.Models;

namespace Sportify_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MusicasController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

       [HttpPost("upload")]
public async Task<IActionResult> UploadMusica(
    IFormFile arquivo,
    IFormFile capa,                // novo parâmetro
    [FromForm] string titulo,
    [FromForm] string artista,
    [FromForm] string tipo)
{
    if (arquivo == null || arquivo.Length == 0)
        return BadRequest("Nenhum arquivo de música enviado.");

    var pastaUploads = Path.Combine(_env.ContentRootPath, "uploads");
    if (!Directory.Exists(pastaUploads))
        Directory.CreateDirectory(pastaUploads);

    // Salva MP3
    var caminhoArquivo = Path.Combine(pastaUploads, arquivo.FileName);
    using (var stream = new FileStream(caminhoArquivo, FileMode.Create))
        await arquivo.CopyToAsync(stream);

    string caminhoCapaUrl = string.Empty;

    if (capa != null && capa.Length > 0)
    {
        var caminhoCapa = Path.Combine(pastaUploads, capa.FileName);
        using (var stream = new FileStream(caminhoCapa, FileMode.Create))
            await capa.CopyToAsync(stream);

        caminhoCapaUrl = "/uploads/" + capa.FileName;
    }

    var musica = new Musica
    {
        Titulo = titulo,
        Artista = artista,
        Tipo = tipo,
        CaminhoArquivo = "/uploads/" + arquivo.FileName,
        CaminhoCapa = caminhoCapaUrl
    };

    _context.Musicas.Add(musica);
    await _context.SaveChangesAsync();

    return Ok(musica);
}


        [HttpGet]
        public async Task<IActionResult> GetMusicas()
        {
            var musicas = await _context.Musicas.ToListAsync();
            return Ok(musicas);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMusica(int id)
        {
            var musica = await _context.Musicas.FindAsync(id);
            if (musica == null)
                return NotFound();

            _context.Musicas.Remove(musica);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
