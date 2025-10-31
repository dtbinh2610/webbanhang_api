namespace webbanhang_api.Models
{
    public class Category
    {
        public int id { get; set; } 
        public string name { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
