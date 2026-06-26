using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop.Infrastructure;
using MiniBlogEntity.Data;
using MiniBlogEntity.DTOs.Autores;
using MiniBlogEntity.Models;

namespace MiniBlogEntity.Controllers
{
    [ApiController]
    [Route("Api/autor")]
    public class AutorController : ControllerBase
    {
        private readonly BlogContext _blogContext;
        public AutorController(BlogContext blogContext)
        {
            _blogContext = blogContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAutores()
        {
            var autores = await _blogContext.Autores
                 .AsNoTracking()
                 .Select(a => new AutorResponseDTO
                 {
                     Id = a.Id,
                     Nombre = a.Nombre,
                 }).ToListAsync();

            return Ok(autores);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAutor([FromBody] AutorCreateDTO dto)
        {
            var autor = new Autor
            {
                Nombre = dto.Nombre
            };

            _blogContext.Autores.Add(autor);
            await _blogContext.SaveChangesAsync();

            var nAutor = new AutorResponseDTO
            {
                Id = autor.Id,
                Nombre = autor.Nombre,
            };

            return Ok(nAutor);

        }


    }
}
