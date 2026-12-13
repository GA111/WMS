namespace WMS.Model
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PutRecord")]
    public partial class PutRecord
    {
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string put_no { get; set; }

        public int? handler { get; set; }

        [StringLength(100)]
        public string supplier { get; set; }

        public int? witness { get; set; }

        [StringLength(200)]
        public string remark { get; set; }

        public DateTime? put_time { get; set; }
    }
}
