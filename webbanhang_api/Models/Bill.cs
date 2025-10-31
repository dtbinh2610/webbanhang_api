using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webbanhang_api.Models
{
    public class Bill
    {
        [Key]
        public int id { get; set; }
        // khoa ngoai den user
        [ForeignKey(nameof(User))]
        public int userId { get; set; }
        public required User User { get; set; }
        public DateTime Created { get; set; }
  
        public float totalPrice { get; set; }
        public ICollection<BillDetail> BillDetails { get; set; }

    }
}
