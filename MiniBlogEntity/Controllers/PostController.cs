using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBlogEntity.Data;
using MiniBlogEntity.DTOs.Posts;
using MiniBlogEntity.Models;

namespace MiniBlogEntity.Controllers
{
    [ApiController]
    [Route("api/posts")]
    public class PostController : ControllerBase
    {
        private readonly BlogContext _blogContext;
        public PostController(BlogContext blogContext)
        {
            _blogContext = blogContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPosts()
        {
            var post = await _blogContext.Posts
                .AsNoTracking()
                .Include(a => a.Autor)
                .Select(a => new PostResponseDTO
                {
                    Id = a.Id,
                    Titulo = a.Titulo,
                    Contenido = a.Contenido,
                    AutorId = a.Autor!.Id,
                    AutorNombre = a.Autor!.Nombre,
                }).ToListAsync();

            return Ok(post);
        }

        [HttpPost]
        public async Task<IActionResult> SaveNewPost([FromBody] PostCreateDTO dto)
        {
            var autorExiste = await _blogContext.Autores
                .AnyAsync(a => a.Id == dto.AutorId);

            if (!autorExiste)
                return BadRequest(new { Mensaje = $"El Autor con el id {dto.AutorId} no existe" });

            var post = new Post
            {
                Titulo = dto.Titulo,
                Contenido = dto.Contenido,
                AutorId = dto.AutorId,
            };

            _blogContext.Posts.Add(post);
            await _blogContext.SaveChangesAsync();

            await _blogContext.Entry(post).Reference(p => p.Autor).LoadAsync();

            return Ok(new PostResponseDTO
            {
                Titulo = post.Titulo,
                Contenido = post.Contenido,
                AutorId = post.AutorId,
                AutorNombre = post.Autor!.Nombre,
            });

        }
    }
}
