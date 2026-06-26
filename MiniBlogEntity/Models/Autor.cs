namespace MiniBlogEntity.Models
{
    public class Autor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = String.Empty;

        public List<Post> Posts { get; set; } = new List<Post>();
    }
}
