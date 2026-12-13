namespace WMS.Model
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CheckRecordItem")]
    public partial class CheckRecordItem
    {
        public int id { get; set; }

        public int check_id { get; set; }

        public int product_id { get; set; }

        public decimal book_qty { get; set; }

        public decimal real_qty { get; set; }

        public decimal diff_qty { get; set; }
    }
}
