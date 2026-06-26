namespace MiniBlogEntity.DTOs.Posts
{
    public class PostResponseDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Contenido {  get; set; } = string.Empty;
        public int AutorId { get; set; }
        public string AutorNombre {  get; set; } = string.Empty;
    }
}
