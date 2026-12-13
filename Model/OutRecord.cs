namespace WMS.Model
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OutRecord")]
    public partial class OutRecord
    {
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string out_no { get; set; }

        public int? handler { get; set; }

        [StringLength(100)]
        public string receiver { get; set; }

        public int? witness { get; set; }

        [StringLength(100)]
        public string purpose { get; set; }

        [StringLength(200)]
        public string remark { get; set; }

        public DateTime? out_time { get; set; }
    }
}
