namespace MiniBlogEntity.DTOs.Posts
{
    public class PostCreateDTO
    {
        public string Titulo { get; set; } = string.Empty;
        public string Contenido {  get; set; } = string.Empty;
        public int AutorId { get; set; }

    }
}
