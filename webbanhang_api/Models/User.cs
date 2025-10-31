using System.ComponentModel.DataAnnotations;

namespace webbanhang_api.Models
{
    public class User
    {
        [Key]
        [Required]
        public int id { get; set; }
        [Required]
        public  string username { get; set; }
        [Required]
        public  string password { get; set; }
        public ICollection<Bill> Bill { get; set; }


    }
}
