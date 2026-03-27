namespace AppRazor.src.Common.Models
{
    public class Pagination<T>
    {
        public int Total { get; set; }
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int? Pagina { get; set; }
        public int? Limite { get; set; }
    }
}
