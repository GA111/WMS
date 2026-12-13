namespace WMS.Model
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PutRecordItem")]
    public partial class PutRecordItem
    {
        public int id { get; set; }

        public int put_id { get; set; }

        public int product_id { get; set; }

        public decimal put_quantity { get; set; }
    }
}
