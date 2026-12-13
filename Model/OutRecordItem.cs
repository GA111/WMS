namespace WMS.Model
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OutRecordItem")]
    public partial class OutRecordItem
    {
        public int id { get; set; }

        public int out_id { get; set; }

        public int product_id { get; set; }

        public decimal out_quantity { get; set; }
    }
}
