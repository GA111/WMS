namespace WMS.Model
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CheckRecord")]
    public partial class CheckRecord
    {
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string check_no { get; set; }

        public int? handler { get; set; }

        public int? witness { get; set; }

        [StringLength(200)]
        public string remark { get; set; }

        public DateTime? handle_time { get; set; }
    }
}
