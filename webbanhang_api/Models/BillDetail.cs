using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace webbanhang_api.Models
{
    [PrimaryKey(nameof(BillId), nameof(ProductId))]

    public class BillDetail
    {
        public int BillId { get; set; }
        public required Bill Bill { get; set; }

        public int ProductId { get; set; }
        public required Product Product { get; set; }

        public int Quantity { get; set; }


    }
}
