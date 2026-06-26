namespace MiniBlogEntity.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = String.Empty;
        public string Contenido {  get; set; } = String.Empty;

        public int AutorId { get; set; }
        public Autor? Autor { get; set; }
    }
}
