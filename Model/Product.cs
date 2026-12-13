namespace WMS.Model
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product")]
    public partial class Product
    {
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string product_no { get; set; }

        [Required]
        [StringLength(100)]
        public string product_name { get; set; }

        [StringLength(50)]
        public string category { get; set; }

        public decimal? quantity { get; set; }

        [StringLength(50)]
        public string place { get; set; }

        public DateTime? create_time { get; set; }

        public decimal? price { get; set; }
        public DateTime? update_time { get; set; }
    }
}
